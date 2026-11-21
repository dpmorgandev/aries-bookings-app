namespace Aries.Bookings.Api.Contracts;

/// <summary>RES-4's menu item (api-contract C9 amendment AC): <c>{id, name, description, retired}</c>.</summary>
public sealed record CateringItemResponse(Guid Id, string Name, string Description, bool Retired);
