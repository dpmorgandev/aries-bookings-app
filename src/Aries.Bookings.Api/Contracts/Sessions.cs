namespace Aries.Bookings.Api.Contracts;

public sealed record SessionRequest(string Email, string Password);

public sealed record DemoSessionRequest(Guid UserId);

public sealed record SessionResponse(string AccessToken, DateTimeOffset ExpiresAt, UserResponse User);

public sealed record DemoAccountResponse(Guid UserId, string Name, string Role);
