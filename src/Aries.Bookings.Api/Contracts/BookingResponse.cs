namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// A booking or a block (api-contract C9, amendment AC). <c>Status</c> is <c>Active</c>, <c>Pending</c> or
/// <c>Cancelled</c>; a block has no <c>BookedFor</c>, attendees or title. <c>Catering</c> is RES-4's order, null when the booking has none. <c>ReleasedAt</c> is BOOK-7's
/// release instant: a released row reads <c>Cancelled</c> with no <c>CancelledAt</c>, <c>CancelledBy</c> or <c>CancelReason</c>.
/// </summary>
public sealed record BookingResponse(
    Guid Id,
    string Kind,
    string Status,
    ResourceSummaryResponse Resource,
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Attendees,
    string? Title,
    CateringResponse? Catering,
    PersonResponse? BookedFor,
    PersonResponse BookedBy,
    DateTimeOffset? CancelledAt,
    PersonResponse? CancelledBy,
    string? CancelReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CheckedInAt,
    DateTimeOffset? ReleasedAt);
