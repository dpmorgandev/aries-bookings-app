using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Services;

/// <summary>
/// <c>GET /api/bookings?resourceId=&amp;userId=&amp;type=&amp;status=&amp;kind=&amp;from=&amp;to=&amp;sort=&amp;page=&amp;pageSize=</c>
/// (api-contract C8.6). <c>From</c> and <c>To</c> are office-local dates (Europe/London), both inclusive;
/// <c>NewestFirst</c> is <c>sort=-start</c>.
/// </summary>
public sealed record BookingQuery(
    Guid? ResourceId,
    Guid? UserId,
    string? TypeCode,
    BookingStatus? Status,
    BookingKind? Kind,
    DateOnly? From,
    DateOnly? To,
    bool NewestFirst,
    int PageNumber,
    int PageSize,
    IReadOnlySet<BookingStatus>? Statuses = null);
