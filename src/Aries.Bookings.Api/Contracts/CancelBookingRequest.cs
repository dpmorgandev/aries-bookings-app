namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/bookings/{id}/cancellation</c> (api-contract C8.6): the reason is optional, except for an admin cancelling someone else's.</summary>
public sealed record CancelBookingRequest(string? Reason);
