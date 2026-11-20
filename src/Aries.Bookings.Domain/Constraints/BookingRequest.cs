using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Constraints;

/// <summary>
/// What <see cref="ConstraintSet.Check"/> checks (BOOK-3): the asked slot on the resource, for <paramref name="ForUser"/>
/// (BOOK-10: CON-5, CON-6 and CON-8 apply to them), at <paramref name="Now"/>. <paramref name="ForUserBookingsOfType"/>
/// are the for user's bookings on resources of this resource's type, for CON-8; the one with
/// <paramref name="BookingId"/> (a change, BOOK-5) never counts against itself.
/// </summary>
public sealed record BookingRequest(
    Guid BookingId,
    Resource Resource,
    User ForUser,
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Attendees,
    IReadOnlyList<Booking> ForUserBookingsOfType,
    DateTimeOffset Now);
