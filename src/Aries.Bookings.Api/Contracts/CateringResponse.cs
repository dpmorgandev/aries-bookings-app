namespace Aries.Bookings.Api.Contracts;

/// <summary>A booking's catering order (api-contract C9 amendment AC, RES-4): the order's own status is <c>Active</c> or <c>Cancelled</c>.</summary>
public sealed record CateringResponse(Guid ItemId, string ItemName, int Headcount, string? Notes, string Status);
