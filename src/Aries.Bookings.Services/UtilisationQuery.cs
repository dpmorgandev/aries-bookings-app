namespace Aries.Bookings.Services;

/// <summary>
/// <c>GET /api/utilisation?from=&amp;to=&amp;type=&amp;resourceId=</c> and <c>…/insights</c> (api-contract C8.7):
/// <c>From</c> and <c>To</c> are London dates, both inclusive (C1.4); the range is at most 366 days.
/// </summary>
public sealed record UtilisationQuery(DateOnly From, DateOnly To, string? TypeCode, Guid? ResourceId);
