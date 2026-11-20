using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Bookings;

/// <summary>
/// What BOOK-9's offers are re-checked against once constraints exist (api-contract C2.5): every offer must pass the
/// effective constraints of the resource it is on, for this user, and its resource's CON-7 buffer counts as held time.
/// </summary>
public sealed record AlternativeContext(
    User ForUser,
    IReadOnlyDictionary<Guid, ConstraintSet> RulesByResource,
    IReadOnlyList<Booking> ForUserBookingsOfType)
{
    internal int BufferOf(Resource resource) => RulesOf(resource).BufferMinutes;

    internal bool Allows(Resource resource, Guid bookingId, DateTimeOffset start, DateTimeOffset end, int? attendees, DateTimeOffset now) =>
        RulesOf(resource).Check(new BookingRequest(bookingId, resource, ForUser, start, end, attendees, ForUserBookingsOfType, now)).Count == 0;

    private ConstraintSet RulesOf(Resource resource) => RulesByResource.GetValueOrDefault(resource.Id, ConstraintSet.None);
}
