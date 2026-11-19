namespace Aries.Bookings.Api.Contracts;

/// <summary>RES-2's answer (api-contract C8.3). <c>AffectedBookings</c> is always empty until bookings exist (F4).</summary>
public sealed record ResourceRetirementResponse(ResourceResponse Resource, IReadOnlyList<object> AffectedBookings);
