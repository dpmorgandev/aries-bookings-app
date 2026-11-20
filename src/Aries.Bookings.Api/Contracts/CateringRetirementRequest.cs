namespace Aries.Bookings.Api.Contracts;

/// <summary><c>POST /api/catering-items/{id}/retirement</c> (api-contract C8.3): the reason is optional, the signed menu has no field for it.</summary>
public sealed record CateringRetirementRequest(string? Reason);
