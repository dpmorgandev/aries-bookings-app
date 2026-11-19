namespace Aries.Bookings.Api.Contracts;

/// <summary>Api-contract amendment AC's <c>ResourceSummary</c>: what a booking list shows of its resource.</summary>
public sealed record ResourceSummaryResponse(Guid Id, string Name, string Type, int? Seats, string? Plate);
