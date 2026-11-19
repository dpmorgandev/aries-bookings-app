using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Bookings;

/// <summary>
/// BOOK-9 (api-contract C2.5): what to offer when a slot is refused. First at most <see cref="MaxPerKind"/> of the
/// nearest free slots of the same length on the same resource that office day (Europe/London), nearest first; then at
/// most <see cref="MaxPerKind"/> other active resources of the same type, free for the asked slot, with seats for the
/// attendees and every feature asked (RES-3's search). Every offer is re-checked as a new booking would be (on the
/// 15-minute grid, not in the past, not retired, free), so accepting it succeeds unless someone books it first.
/// </summary>
public static class BookingAlternatives
{
    public const int MaxPerKind = 3;

    /// <param name="resource">The resource the refused slot was asked on.</param>
    /// <param name="start">The refused slot's start.</param>
    /// <param name="end">The refused slot's end.</param>
    /// <param name="attendees">The seats asked for.</param>
    /// <param name="features">The features asked for.</param>
    /// <param name="candidates">Resources that may be offered instead; only those that fit are kept.</param>
    /// <param name="bookings">Bookings and blocks on <paramref name="resource"/> and the candidates around that day.</param>
    /// <param name="ignoreBookingId">The booking being changed (BOOK-5), which never blocks its own alternatives.</param>
    /// <param name="now">The use case's one reading of the clock.</param>
    public static IReadOnlyList<Alternative> Find(
        Resource resource,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        IReadOnlySet<RoomFeature> features,
        IReadOnlyList<Resource> candidates,
        IReadOnlyList<Booking> bookings,
        Guid? ignoreBookingId,
        DateTimeOffset now)
    {
        var holding = bookings.Where(booking => booking.IsActive && booking.Id != ignoreBookingId).ToList();
        return
        [
            .. SameResourceOtherTimes(resource, start, end, holding, now),
            .. OtherResourcesSameTime(resource, start, end, attendees, features, candidates, holding, now),
        ];
    }

    private static IEnumerable<Alternative> SameResourceOtherTimes(
        Resource resource, DateTimeOffset start, DateTimeOffset end, List<Booking> holding, DateTimeOffset now)
    {
        var length = end - start;
        if (resource.IsRetired || length <= TimeSpan.Zero)
        {
            return [];
        }

        var day = OfficeTime.DateOf(start);
        var dayStart = OfficeTime.StartOfDay(day);
        var dayEnd = OfficeTime.StartOfDay(day.AddDays(1));
        var slotCount = (int)((dayEnd - dayStart - length) / OfficeTime.Grid) + 1;
        return Enumerable.Range(0, Math.Max(slotCount, 0))
            .Select(step => dayStart + (step * OfficeTime.Grid))
            .Where(slotStart => slotStart != start && slotStart >= now && IsFree(resource.Id, slotStart, slotStart + length, holding))
            .OrderBy(slotStart => (slotStart - start).Duration())
            .ThenBy(slotStart => slotStart)
            .Take(MaxPerKind)
            .Select(slotStart => new Alternative(
                AlternativeKind.SameResourceOtherTime, resource.Id, resource.Name, slotStart, slotStart + length, resource.Seats));
    }

    private static IEnumerable<Alternative> OtherResourcesSameTime(
        Resource resource,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        IReadOnlySet<RoomFeature> features,
        IReadOnlyList<Resource> candidates,
        List<Booking> holding,
        DateTimeOffset now) =>
        start < now
            ? []
            : candidates
                .Where(candidate => candidate.Id != resource.Id && candidate.TypeCode == resource.TypeCode && !candidate.IsRetired)
                .Where(candidate => (candidate.Seats ?? 0) >= (attendees ?? 0) && features.IsSubsetOf(candidate.Features))
                .Where(candidate => IsFree(candidate.Id, start, end, holding))
                .OrderBy(candidate => candidate.Seats)
                .ThenBy(candidate => candidate.Name, StringComparer.Ordinal)
                .Take(MaxPerKind)
                .Select(candidate => new Alternative(
                    AlternativeKind.OtherResourceSameTime, candidate.Id, candidate.Name, start, end, candidate.Seats));

    private static bool IsFree(Guid resourceId, DateTimeOffset from, DateTimeOffset to, List<Booking> holding) =>
        !holding.Any(booking => booking.ResourceId == resourceId && booking.Start < to && booking.OccupiedUntil > from);
}
