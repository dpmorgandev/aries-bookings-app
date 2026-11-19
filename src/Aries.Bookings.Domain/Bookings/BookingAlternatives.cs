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
        DateTimeOffset now) =>
        throw new NotImplementedException();
}
