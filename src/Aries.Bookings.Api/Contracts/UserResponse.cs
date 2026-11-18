namespace Aries.Bookings.Api.Contracts;

public sealed record UserResponse(Guid Id, string Name, string Email, string Role, bool IsDriver, bool Active);
