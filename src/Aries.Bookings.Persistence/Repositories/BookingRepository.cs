using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Persistence.Mappers;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>
/// The <c>bookings</c> table, blocks included. Every read is one query joined to its resource and people (no N+1).
/// Reads are tracked, so a later <see cref="Update"/> changes the very record that was read and the <c>xmin</c> check
/// sees what was read.
/// </summary>
internal sealed class BookingRepository(BookingsDbContext db) : IBookingRepository
{
    private static readonly string[] ActiveStatuses = [nameof(BookingStatus.Pending), nameof(BookingStatus.Confirmed)];

    private static readonly TimeSpan ReleaseGrace = TimeSpan.FromMinutes(15);

    private static readonly string Active = nameof(CateringOrderStatus.Active);

    private sealed class BookingRow
    {
        public required BookingRecord Booking { get; init; }

        public required ResourceRecord Resource { get; init; }

        public string? ForUserName { get; init; }

        public required string MadeByName { get; init; }

        public string? CancelledByName { get; init; }
    }

    private IQueryable<BookingRow> Rows() =>
        from booking in db.Set<BookingRecord>()
        join resource in db.Set<ResourceRecord>() on booking.ResourceId equals resource.Id
        join madeBy in db.Set<UserRecord>() on booking.MadeByUserId equals madeBy.Id
        join forUser in db.Set<UserRecord>() on booking.ForUserId equals forUser.Id into forUsers
        from forUser in forUsers.DefaultIfEmpty()
        join canceller in db.Set<UserRecord>() on booking.CancelledByUserId equals canceller.Id into cancellers
        from canceller in cancellers.DefaultIfEmpty()
        select new BookingRow
        {
            Booking = booking,
            Resource = resource,
            ForUserName = forUser.Name,
            MadeByName = madeBy.Name,
            CancelledByName = canceller.Name,
        };

    public async Task<BookingView?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var row = await Rows().SingleOrDefaultAsync(row => row.Booking.Id == id, ct);
        return row is null ? null : (await ToViewsAsync([row], ct))[0];
    }

    public async Task<Page<BookingView>> ListAsync(BookingQuery query, CancellationToken ct)
    {
        var kind = query.Kind?.ToString();
        var statuses = query.Statuses?.Select(status => status.ToString()).ToArray();
        var from = query.From is { } fromDate ? OfficeTime.StartOfDay(fromDate) : (DateTimeOffset?)null;
        var before = query.To is { } toDate && toDate < DateOnly.MaxValue ? OfficeTime.StartOfDay(toDate.AddDays(1)) : (DateTimeOffset?)null;
        var after = query.StartsAfterNow ? query.Now : null;
        var matching = Rows()
            .AsNoTracking()
            .Where(row => query.ResourceId == null || row.Booking.ResourceId == query.ResourceId)
            .Where(row => query.UserId == null || row.Booking.ForUserId == query.UserId)
            .Where(row => query.TypeCode == null || row.Resource.TypeCode == query.TypeCode)
            .Where(row => kind == null || row.Booking.Kind == kind)
            .Where(row => statuses == null || statuses.Contains(row.Booking.Status))
            .Where(row => from == null || row.Booking.StartsAt >= from)
            .Where(row => before == null || row.Booking.StartsAt < before)
            .Where(row => after == null || row.Booking.StartsAt > after);

        var totalCount = await matching.CountAsync(ct);
        var ordered = query.NewestFirst
            ? matching.OrderByDescending(row => row.Booking.StartsAt).ThenBy(row => row.Booking.Id)
            : matching.OrderBy(row => row.Booking.StartsAt).ThenBy(row => row.Booking.Id);
        var rows = await ordered.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new Page<BookingView>(await ToViewsAsync(rows, ct), query.PageNumber, query.PageSize, totalCount);
    }

    /// <summary>Tracked: RES-5 cancels the rows it returns, through <see cref="Update"/>.</summary>
    public async Task<IReadOnlyList<BookingView>> ListActiveOverlappingAsync(
        IReadOnlyCollection<Guid> resourceIds, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        var rows = await Rows()
            .Where(row => ActiveStatuses.Contains(row.Booking.Status) && resourceIds.Contains(row.Booking.ResourceId))
            .Where(row => row.Booking.StartsAt < to && row.Booking.OccupiedUntil > from)
            .OrderBy(row => row.Booking.StartsAt)
            .ToListAsync(ct);
        return await ToViewsAsync(rows, ct);
    }

    /// <summary>Data-model C9's one load: both kinds, <c>Confirmed</c> only, read without tracking; their own end, not the buffer's.</summary>
    public async Task<IReadOnlyList<Booking>> ListConfirmedOverlappingAsync(
        IReadOnlyCollection<Guid> resourceIds, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        var confirmed = nameof(BookingStatus.Confirmed);
        var records = await db.Set<BookingRecord>()
            .AsNoTracking()
            .Where(booking => booking.Status == confirmed && resourceIds.Contains(booking.ResourceId))
            .Where(booking => booking.StartsAt < to && booking.EndsAt > from)
            .OrderBy(booking => booking.StartsAt)
            .ToListAsync(ct);
        return [.. records.Select(BookingMapper.ToDomain)];
    }

    public async Task<IReadOnlyList<BookingView>> ListFutureActiveAsync(Guid resourceId, DateTimeOffset now, CancellationToken ct)
    {
        var rows = await Rows()
            .AsNoTracking()
            .Where(row => ActiveStatuses.Contains(row.Booking.Status) && row.Booking.ResourceId == resourceId && row.Booking.StartsAt > now)
            .OrderBy(row => row.Booking.StartsAt)
            .ToListAsync(ct);
        return await ToViewsAsync(rows, ct);
    }

    /// <summary>CON-8's count: served by <c>ix_bookings_for_user_starts_at</c>, run after the for user's row is locked.</summary>
    public async Task<IReadOnlyList<Booking>> ListActiveFutureForUserOfTypeAsync(
        Guid userId, string typeCode, DateTimeOffset now, CancellationToken ct)
    {
        var records = await (
            from booking in db.Set<BookingRecord>().AsNoTracking()
            join resource in db.Set<ResourceRecord>() on booking.ResourceId equals resource.Id
            where booking.ForUserId == userId && resource.TypeCode == typeCode
                && ActiveStatuses.Contains(booking.Status) && booking.StartsAt > now
            orderby booking.StartsAt
            select booking).ToListAsync(ct);
        return [.. records.Select(BookingMapper.ToDomain)];
    }

    /// <summary>BOOK-7 (api-contract C8.6.1.3): tracked, so the release changes these very records; rooms only, start + 15 min &lt; now &lt; end.</summary>
    public async Task<IReadOnlyList<BookingView>> ListDueForReleaseAsync(DateTimeOffset now, CancellationToken ct)
    {
        var confirmed = nameof(BookingStatus.Confirmed);
        var kind = nameof(BookingKind.Booking);
        var graceEnded = now - ReleaseGrace;
        var rows = await Rows()
            .Where(row => row.Booking.Kind == kind && row.Booking.Status == confirmed && row.Resource.TypeCode == ResourceTypeCodes.Room)
            .Where(row => row.Booking.CheckedInAt == null && row.Booking.StartsAt < graceEnded && row.Booking.EndsAt > now)
            .OrderBy(row => row.Booking.StartsAt)
            .ToListAsync(ct);
        return await ToViewsAsync(rows, ct);
    }

    public void Add(Booking booking) => db.Set<BookingRecord>().Add(BookingMapper.ToRecord(booking));

    public void Update(Booking booking) =>
        BookingMapper.Apply(booking, db.Set<BookingRecord>().Local.Single(record => record.Id == booking.Id));

    /// <summary>The views of these rows, their catering orders read in one more query however many bookings there are.</summary>
    private async Task<IReadOnlyList<BookingView>> ToViewsAsync(IReadOnlyList<BookingRow> rows, CancellationToken ct)
    {
        var bookingIds = rows.Select(row => row.Booking.Id).ToList();
        var orders = await (
            from order in db.Set<CateringOrderRecord>().AsNoTracking()
            join item in db.Set<CateringItemRecord>() on order.CateringItemId equals item.Id
            where bookingIds.Contains(order.BookingId)
            select new { Order = order, ItemName = item.Name }).ToListAsync(ct);
        var shown = orders
            .GroupBy(entry => entry.Order.BookingId)
            .ToDictionary(
                group => group.Key,
                group => group.OrderByDescending(entry => entry.Order.Status == Active).ThenByDescending(entry => entry.Order.CreatedAt).First());
        return [.. rows.Select(row => ToView(row, shown.GetValueOrDefault(row.Booking.Id) is { } entry
            ? new CateringView(CateringMapper.ToDomain(entry.Order), entry.ItemName)
            : null))];
    }

    private static BookingView ToView(BookingRow row, CateringView? catering)
    {
        var booking = BookingMapper.ToDomain(row.Booking);
        return new BookingView(
            booking,
            ResourceMapper.ToDomain(row.Resource),
            booking.ForUserId is { } forUserId ? new UserSummary(forUserId, row.ForUserName!) : null,
            new UserSummary(booking.MadeByUserId, row.MadeByName),
            booking.CancelledByUserId is { } cancelledBy ? new UserSummary(cancelledBy, row.CancelledByName!) : null,
            catering);
    }
}
