namespace Aries.Bookings.Api.Contracts;

/// <summary>Someone named on a booking (api-contract C9's <c>{id, name}</c>).</summary>
public sealed record PersonResponse(Guid Id, string Name);
