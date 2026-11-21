using Aries.Bookings.Domain.Audit;

namespace Aries.Bookings.Services;

/// <summary>
/// <c>GET /api/activity-entries?userId=&amp;entityType=&amp;entityId=&amp;action=&amp;channel=&amp;from=&amp;to=&amp;page=&amp;pageSize=</c>
/// (api-contract C8.8, AUDIT-2). <c>From</c> and <c>To</c> are London dates, both inclusive (C1.4). Newest first.
/// </summary>
public sealed record ActivityQuery(
    Guid? UserId,
    string? EntityType,
    Guid? EntityId,
    string? Action,
    Channel? Channel,
    DateOnly? From,
    DateOnly? To,
    int PageNumber,
    int PageSize);
