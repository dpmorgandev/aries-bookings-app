namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/bookings/{id}/approval</c> (api-contract C8.6, CON-9): the reason is optional.</summary>
public sealed record ApprovalRequest(string? Reason);
