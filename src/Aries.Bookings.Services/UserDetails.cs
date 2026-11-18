using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

/// <summary>The fields an admin sets on create and replaces on update (api-contract C8.2).</summary>
public sealed record UserDetails(string Name, string Email, Role Role, bool IsDriver);
