using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

/// <summary><c>GET /api/users?search=&amp;role=&amp;active=&amp;page=&amp;pageSize=</c> (api-contract C8.2).</summary>
public sealed record UserQuery(string? Search, Role? Role, bool? Active, int PageNumber, int PageSize);
