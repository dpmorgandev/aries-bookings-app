using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The slot a booking use case was asked for, with what BOOK-9's offers are re-checked against.</summary>
internal sealed record AskedSlot(
    Resource Resource,
    User ForUser,
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Attendees,
    Guid BookingId,
    IReadOnlyList<Booking> ForUserBookingsOfType);

/// <summary>
/// BOOK-1's overlap and BOOK-9's alternatives (api-contract C2.5): the 409 that names the slot taken, and the offers
/// that go with it or with a 422 whose every violation another slot or resource could fix (CON-4..7).
/// </summary>
internal sealed class BookingConflicts(IBookingRepository bookings, IResourceRepository resources, IConstraintRepository constraints)
{
    private static readonly HashSet<string> RulesAnAlternativeCanFix = [RuleIds.Con4, RuleIds.Con5, RuleIds.Con6, RuleIds.Con7];

    /// <summary>A booking asks for no features, so BOOK-9 keeps every feature of its resource optional.</summary>
    private static readonly IReadOnlySet<RoomFeature> NoFeatures = new HashSet<RoomFeature>();

    /// <summary>The active rows on the booking's resource that its slot (buffer included) overlaps.</summary>
    public Task<IReadOnlyList<BookingView>> ListClashesAsync(Booking booking, CancellationToken ct) =>
        bookings.ListActiveOverlappingAsync([booking.ResourceId], booking.Start, booking.OccupiedUntil, ct);

    public async Task<Booking?> FindClashAsync(Booking booking, CancellationToken ct) =>
        booking.FindClash((await ListClashesAsync(booking, ct)).Select(view => view.Booking));

    /// <summary>
    /// BOOK-1's 409: names the clashing slot and carries BOOK-9's alternatives. With no <paramref name="clash"/> yet (the
    /// save lost a race, architecture C5.2) it reloads the row that won.
    /// </summary>
    public async Task<Result<T>> OverlapAsync<T>(AskedSlot asked, Booking booking, Booking? clash, DateTimeOffset now, CancellationToken ct)
    {
        var held = clash ?? await FindClashAsync(booking, ct) ?? booking;
        return Result<T>.Failure(new RuleViolation(
            RuleIds.Book1,
            ViolationKind.Conflict,
            $"{asked.Resource.Name} is booked {OfficeTime.DescribeSlot(held.Start, held.End)} (including a {held.BufferMinutes} min buffer). "
            + "Pick another time or another room.",
            new Dictionary<string, object?>
            {
                ["conflict"] = new ConflictSlot(held.Start, held.End),
                ["alternatives"] = await AlternativesAsync(asked, now, ct),
            }));
    }

    /// <summary>A 422 (BOOK-3): every violation, and BOOK-9's alternatives too when each one is something another slot or resource could fix.</summary>
    public async Task<Result<T>> RefusedAsync<T>(IReadOnlyList<RuleViolation> violations, AskedSlot asked, DateTimeOffset now, CancellationToken ct)
    {
        if (violations.Any(violation => !RulesAnAlternativeCanFix.Contains(violation.RuleId)))
        {
            return Result<T>.Failure([.. violations]);
        }

        var extensions = new Dictionary<string, object?> { ["alternatives"] = await AlternativesAsync(asked, now, ct) };
        return Result<T>.Failure([.. violations.Select(violation => violation with { Extensions = extensions })]);
    }

    private async Task<IReadOnlyList<Alternative>> AlternativesAsync(AskedSlot asked, DateTimeOffset now, CancellationToken ct)
    {
        var resource = asked.Resource;
        var candidates = await resources.ListActiveOfTypeAsync(resource.TypeCode, ct);
        var rules = await constraints.EffectiveForAsync(candidates, resource.TypeCode, ct);
        var day = OfficeTime.DateOf(asked.Start);
        var dayEnd = OfficeTime.StartOfDay(day.AddDays(1));
        var longestBuffer = rules.Values.Select(set => set.BufferMinutes).DefaultIfEmpty(0).Max();
        var around = await bookings.ListActiveOverlappingAsync(
            [.. candidates.Select(candidate => candidate.Id).Append(resource.Id).Distinct()],
            OfficeTime.StartOfDay(day),
            (asked.End > dayEnd ? asked.End : dayEnd).AddMinutes(longestBuffer),
            ct);
        return BookingAlternatives.Find(
            resource,
            asked.Start,
            asked.End,
            asked.Attendees,
            NoFeatures,
            candidates,
            [.. around.Select(view => view.Booking)],
            asked.BookingId,
            now,
            new AlternativeContext(asked.ForUser, rules, asked.ForUserBookingsOfType));
    }
}
