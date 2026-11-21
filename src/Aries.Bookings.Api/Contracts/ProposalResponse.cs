namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// A proposal on the wire (assistant C6). <c>Status</c> is <c>Pending</c>, <c>Confirmed</c>, <c>Rejected</c> or
/// <c>Failed</c>; <c>BookingId</c> is null for a new booking, and the slot is the new one for a change.
/// </summary>
public sealed record ProposalResponse(
    Guid Id,
    string Kind,
    string Summary,
    Guid ResourceId,
    DateTimeOffset Start,
    DateTimeOffset End,
    int? Attendees,
    Guid? BookingId,
    string Status,
    DateTimeOffset ExpiresAt);
