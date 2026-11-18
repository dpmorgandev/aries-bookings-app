namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/users/{id}/deactivation</c>: the reason is optional (AUDIT-1).</summary>
public sealed record DeactivationRequest(string? Reason);
