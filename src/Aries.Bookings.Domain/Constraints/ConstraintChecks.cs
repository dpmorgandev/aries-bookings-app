using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Constraints;

/// <summary>
/// The CON-1..8 checks, one per kind, each a 422 whose message says what is wrong and how to fix it in api-contract
/// C2.8's words. <see cref="ConstraintSet.Check"/> runs them all so one answer lists every violation (BOOK-3).
/// </summary>
internal static class ConstraintChecks
{
    private const int DaysInWeek = 7;

    /// <summary>CON-4: a run of open time other than all week all day lasts under 7 days, so no run reaches past this many days after the start's date.</summary>
    private const int DaysAfterStartWalked = 8;

    public static RuleViolation? Violation(Constraint constraint, BookingRequest request) => constraint switch
    {
        MaxDuration max => TooLong(max, request),
        MinNotice notice => TooLittleNotice(notice, request),
        Horizon horizon => TooFarAhead(horizon, request),
        AvailabilityWindow window => OutsideWindow(window, request),
        WhoMayBook who => NotAllowedToBook(who, request),
        Quota quota => OverQuota(quota, request),
        _ => null,
    };

    /// <summary>CON-5: <paramref name="people"/> (attendees, or a catering headcount) fit the resource's seats.</summary>
    public static RuleViolation? TooManyPeople(Resource resource, int? people) =>
        people is { } asked && resource.Seats is { } seats && asked > seats
            ? Violation(
                RuleIds.Con5,
                $"{asked} people asked; {resource.Name} seats {seats}. Pick a larger room or invite fewer people.")
            : null;

    /// <summary>CON-2 for a catering order: the room booking's start less the order time, against the Catering type's notice.</summary>
    public static RuleViolation? CateringTooLittleNotice(MinNotice notice, DateTimeOffset bookingStart, DateTimeOffset now)
    {
        var startsIn = bookingStart - now;
        return startsIn < TimeSpan.FromMinutes(notice.Minutes)
            ? Violation(
                notice.RuleId,
                $"Catering needs {ConstraintWords.Hours(notice.Minutes / 60.0)} h notice; this meeting starts in {WholeHours(startsIn)} h. "
                + "Remove the catering or move the meeting.")
            : null;
    }

    private static RuleViolation? TooLong(MaxDuration max, BookingRequest request)
    {
        var asked = request.End - request.Start;
        return asked > TimeSpan.FromMinutes(max.Minutes)
            ? Violation(
                max.RuleId,
                $"{ConstraintWords.Hours(asked)} h asked; {request.Resource.Name} allows at most {ConstraintWords.Hours(max.Minutes / 60.0)} h. "
                + "Shorten the booking or pick another room.")
            : null;
    }

    private static RuleViolation? TooLittleNotice(MinNotice notice, BookingRequest request)
    {
        var startsIn = request.Start - request.Now;
        return startsIn < TimeSpan.FromMinutes(notice.Minutes)
            ? Violation(
                notice.RuleId,
                $"{request.Resource.Name} needs {ConstraintWords.Hours(notice.Minutes / 60.0)} h notice; this starts in {WholeHours(startsIn)} h. Pick a later start.")
            : null;
    }

    private static RuleViolation? TooFarAhead(Horizon horizon, BookingRequest request) =>
        IsBeyondHorizon(horizon, request)
            ? Violation(
                horizon.RuleId,
                $"{request.Resource.Name} can be booked up to {horizon.Days} days ahead; {ConstraintWords.Date(request.Start)} is further. Pick an earlier date.")
            : null;

    /// <summary>A horizon reaching past the calendar's end (a stored row written before CON-3 capped it) lets every start through.</summary>
    private static bool IsBeyondHorizon(Horizon horizon, BookingRequest request) =>
        horizon.Days <= (DateTimeOffset.MaxValue - request.Now).Days && request.Start > request.Now.AddDays(horizon.Days);

    private static RuleViolation? OutsideWindow(AvailabilityWindow window, BookingRequest request) =>
        IsInsideOpenHours(window, request.Start, request.End)
            ? null
            : Violation(
                window.RuleId,
                $"{request.Resource.Name} can be booked {ConstraintWords.Window(window)}; {ConstraintWords.Slot(request.Start, request.End)} ends outside it. "
                + "Move it inside those hours.");

    private static RuleViolation? NotAllowedToBook(WhoMayBook who, BookingRequest request)
    {
        var user = request.ForUser;
        var roleAllowed = who.AllowedRoles is not { Count: > 0 } roles || roles.Contains(user.Role);
        var flagCarried = who.RequiredFlag is not { } flag || user.Flags.Contains(flag);
        if (roleAllowed && flagCarried)
        {
            return null;
        }

        return IsDriversOnly(who)
            ? Violation(
                who.RuleId,
                $"{request.Resource.Name} can be booked by drivers only, and {user.Name} is not marked as a driver. "
                + "Ask an admin to mark you as a driver, or book a room.")
            : Violation(
                who.RuleId,
                $"{request.Resource.Name} can be booked by {ConstraintWords.Who(who)} only, and {user.Name} is not one of them. "
                + "Ask an admin for access, or pick another resource.");
    }

    private static RuleViolation? OverQuota(Quota quota, BookingRequest request)
    {
        var held = request.ForUserBookingsOfType.Count(booking =>
            booking.Id != request.BookingId && booking.IsActive && booking.Start > request.Now);
        return held >= quota.Count
            ? Violation(
                quota.RuleId,
                $"{request.ForUser.Name} already has {quota.Count} future {request.Resource.TypeCode} bookings, the most allowed. Cancel one, or pick another day.")
            : null;
    }

    private static bool IsDriversOnly(WhoMayBook who) =>
        who.AllowedRoles is not { Count: > 0 } && who.RequiredFlag == User.DriverFlag;

    /// <summary>
    /// CON-4: <c>[start, end)</c> sits inside one run of open time. Each open London day contributes its own
    /// <c>[opens, closes)</c> (so a 23 h or 25 h day is measured right); a midnight close touches the next open day's
    /// start, and touching periods join. The cost never depends on <paramref name="end"/>: a window open every day all
    /// day holds every range at once, and any other run lasts under a week, so an end beyond the start's London date
    /// plus <see cref="DaysAfterStartWalked"/> is outside.
    /// </summary>
    public static bool IsInsideOpenHours(AvailabilityWindow window, DateTimeOffset start, DateTimeOffset end)
    {
        if (window.Days.Count == DaysInWeek && window.Opens == TimeOnly.MinValue && window.Closes == TimeOnly.MinValue)
        {
            return true;
        }

        var startDate = OfficeTime.DateOf(start);
        var last = OfficeTime.DateOf(end);
        if (last.DayNumber - startDate.DayNumber > DaysAfterStartWalked)
        {
            return false;
        }

        var runs = new List<(DateTimeOffset Opens, DateTimeOffset Closes)>();
        // Day numbers, not DateOnly.AddDays: the calendar's first and last days have no day before or after them.
        var firstDayNumber = Math.Max(startDate.DayNumber - 1, DateOnly.MinValue.DayNumber);
        for (var dayNumber = firstDayNumber; dayNumber <= last.DayNumber; dayNumber++)
        {
            var day = DateOnly.FromDayNumber(dayNumber);
            if (!window.Days.Contains(day.DayOfWeek))
            {
                continue;
            }

            var opens = OfficeTime.ToUtc(day, window.Opens);
            var closes = window.Closes == TimeOnly.MinValue ? OfficeTime.StartOfNextDay(day) : OfficeTime.ToUtc(day, window.Closes);
            if (runs.Count > 0 && opens <= runs[^1].Closes)
            {
                runs[^1] = (runs[^1].Opens, closes);
            }
            else
            {
                runs.Add((opens, closes));
            }
        }

        return runs.Any(run => run.Opens <= start && end <= run.Closes);
    }

    private static long WholeHours(TimeSpan span) => Math.Max(0, (long)Math.Floor(span.TotalHours));

    private static RuleViolation Violation(string ruleId, string message) => new(ruleId, ViolationKind.BusinessRule, message);
}
