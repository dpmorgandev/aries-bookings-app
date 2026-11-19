using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Services;

/// <summary>
/// <c>GET /api/bookings?resourceId=&amp;userId=&amp;type=&amp;status=&amp;kind=&amp;from=&amp;to=&amp;sort=&amp;page=&amp;pageSize=</c>
/// (api-contract C8.6). <c>From</c> and <c>To</c> are office-local dates (Europe/London), both inclusive;
/// <c>NewestFirst</c> is <c>sort=-start</c>. <c>StartsAfterNow</c> keeps only bookings starting after <c>Now</c>, the
/// instant the list use case reads from the clock (RES-2, C8.6).
/// </summary>
public sealed record BookingQuery(
    Guid? ResourceId,
    Guid? UserId,
    string? TypeCode,
    IReadOnlySet<BookingStatus>? Statuses,
    BookingKind? Kind,
    DateOnly? From,
    DateOnly? To,
    bool NewestFirst,
    int PageNumber,
    int PageSize,
    bool StartsAfterNow = false,
    DateTimeOffset? Now = null);
