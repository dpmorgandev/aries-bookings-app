using System.Globalization;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Constraints;

/// <summary>
/// The words constraints speak in: CON-10's plain-text rules, and the pieces api-contract C2.8's problem details fill
/// in (hours, windows, slots, dates). One place, so what the screen shows before a booking and what the refusal says
/// afterwards are the same constraint in the same words.
/// </summary>
internal static class ConstraintWords
{
    private static readonly string[] DayNames = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    private const int MinutesPerDay = 1440;
    private const int MinutesPerHour = 60;
    private const int FewestDaysForARange = 3;

    /// <summary>Whole hours as <c>3</c>, otherwise one decimal as <c>3.5</c> (api-contract C2.8).</summary>
    public static string Hours(double hours) =>
        hours % 1 == 0 ? ((long)hours).ToString(CultureInfo.InvariantCulture) : hours.ToString("0.#", CultureInfo.InvariantCulture);

    public static string Hours(TimeSpan span) => Hours(span.TotalHours);

    /// <summary>A booking's own duration limit: days when it is whole days, else hours, else minutes.</summary>
    public static string Duration(int minutes) => minutes % MinutesPerDay == 0
        ? Plural(minutes / MinutesPerDay, "day")
        : minutes >= MinutesPerHour
            ? $"{Hours(minutes / (double)MinutesPerHour)} h"
            : $"{minutes} min";

    /// <summary>A notice period: hours when it is whole hours or more, else minutes.</summary>
    public static string Notice(int minutes) =>
        minutes >= MinutesPerHour ? $"{Hours(minutes / (double)MinutesPerHour)} h" : $"{minutes} min";

    public static string Window(AvailabilityWindow window) =>
        $"{DaysText(window.Days)} {Time(window.Opens)}–{Time(window.Closes)}";

    /// <summary>A slot in London time without its date, as the web mocks write it: <c>16:00–21:00</c>, <c>18:00–01:00</c> across midnight.</summary>
    public static string Slot(DateTimeOffset start, DateTimeOffset end) =>
        $"{OfficeTime.ToLocal(start).ToString("HH:mm", CultureInfo.InvariantCulture)}–{OfficeTime.ToLocal(end).ToString("HH:mm", CultureInfo.InvariantCulture)}";

    /// <summary>The London date of an instant in UX-1's form, <c>26/01/2027</c>.</summary>
    public static string Date(DateTimeOffset instant) =>
        OfficeTime.ToLocal(instant).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    /// <summary>Who CON-6 lets book, in the plural: <c>drivers</c>, <c>admins</c>, or both together.</summary>
    public static string Who(WhoMayBook who)
    {
        var roles = who.AllowedRoles is { Count: > 0 } allowed
            ? string.Join(" and ", allowed.Order().Select(role => $"{role.ToString().ToLowerInvariant()}s"))
            : null;
        var flag = string.IsNullOrWhiteSpace(who.RequiredFlag) ? null : $"{who.RequiredFlag.Trim().ToLowerInvariant()}s";
        return (roles, flag) switch
        {
            (not null, not null) => $"{roles} who are {flag}",
            (not null, null) => roles,
            _ => flag!,
        };
    }

    public static string Capitalised(string text) => string.Concat(text[..1].ToUpperInvariant(), text[1..]);

    public static string People(int seats) => seats == 1 ? "1 person" : $"{seats} people";

    /// <summary>CON-10's words for one constraint of a resource of <paramref name="typeCode"/>.</summary>
    public static RuleText Describe(Constraint constraint, string typeCode) => constraint switch
    {
        MaxDuration max => new RuleText(max.RuleId, $"Max {Duration(max.Minutes)}"),
        MinNotice notice => new RuleText(notice.RuleId, $"Book {Notice(notice.Minutes)} ahead"),
        Horizon horizon => new RuleText(horizon.RuleId, $"Book up to {Plural(horizon.Days, "day")} ahead"),
        AvailabilityWindow window => new RuleText(window.RuleId, Window(window)),
        WhoMayBook who => new RuleText(who.RuleId, $"{Capitalised(Who(who))} only"),
        BookingBuffer buffer => new RuleText(buffer.RuleId, $"{buffer.Minutes} min turnaround"),
        Quota quota => new RuleText(quota.RuleId, $"Up to {quota.Count} future {typeCode.ToLowerInvariant()} bookings each"),
        RequiresApproval approval => new RuleText(approval.RuleId, "Needs an admin’s approval"),
        _ => throw new ArgumentOutOfRangeException(nameof(constraint), constraint, "Every constraint kind has its words."),
    };

    public static RuleText Capacity(int seats) => new(RuleIds.Con5, $"Up to {People(seats)}");

    public static RuleText CateringNotice(MinNotice notice) => new(notice.RuleId, $"Catering: order {Notice(notice.Minutes)} ahead");

    private static string Plural(int count, string noun) => count == 1 ? $"1 {noun}" : $"{count} {noun}s";

    private static string Time(TimeOnly time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);

    /// <summary>ISO weekdays as runs: <c>Mon–Fri</c> for three or more in a row, otherwise each day named.</summary>
    private static string DaysText(IReadOnlySet<DayOfWeek> days)
    {
        var numbers = days.Select(day => day == DayOfWeek.Sunday ? 7 : (int)day).Order().ToList();
        var parts = new List<string>();
        for (var index = 0; index < numbers.Count;)
        {
            var end = index;
            while (end + 1 < numbers.Count && numbers[end + 1] == numbers[end] + 1)
            {
                end++;
            }

            if (end - index + 1 >= FewestDaysForARange)
            {
                parts.Add($"{DayNames[numbers[index] - 1]}–{DayNames[numbers[end] - 1]}");
            }
            else
            {
                parts.AddRange(numbers.Skip(index).Take(end - index + 1).Select(number => DayNames[number - 1]));
            }

            index = end + 1;
        }

        return string.Join(", ", parts);
    }
}
