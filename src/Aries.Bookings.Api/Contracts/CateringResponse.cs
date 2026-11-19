namespace Aries.Bookings.Api.Contracts;

/// <summary>A booking's catering order (api-contract amendment AC); RES-4's node fills it, so it is always null before.</summary>
public sealed record CateringResponse(Guid ItemId, string ItemName, int Headcount, string? Notes, string Status);
