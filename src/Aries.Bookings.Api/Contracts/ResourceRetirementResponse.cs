namespace Aries.Bookings.Api.Contracts;

/// <summary>RES-2's answer (api-contract C8.3): the retired resource and its future active bookings, which stay active.</summary>
public sealed record ResourceRetirementResponse(ResourceResponse Resource, IReadOnlyList<BookingResponse> AffectedBookings);
