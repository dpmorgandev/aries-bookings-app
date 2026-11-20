using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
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
        return row is null ? null : ToView(row);
    }

    public async Task<Page<BookingView>> ListAsync(BookingQuery query, CancellationToken ct)
    {
        var kind = query.Kind?.ToString();
        var statuses = query.Statuses?.Select(status => status.ToString()).ToArray();
        var from = query.From is { } fromDate ? OfficeTime.StartOfDay(fromDate) : (DateTimeOffset?)null;
        var before = query.To is { } toDate ? OfficeTime.StartOfDay(toDate.AddDays(1)) : (DateTimeOffset?)null;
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
        return new Page<BookingView>([.. rows.Select(ToView)], query.PageNumber, query.PageSize, totalCount);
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
        return [.. rows.Select(ToView)];
    }

    public async Task<IReadOnlyList<BookingView>> ListFutureActiveAsync(Guid resourceId, DateTimeOffset now, CancellationToken ct)
    {
        var rows = await Rows()
            .AsNoTracking()
            .Where(row => ActiveStatuses.Contains(row.Booking.Status) && row.Booking.ResourceId == resourceId && row.Booking.StartsAt > now)
            .OrderBy(row => row.Booking.StartsAt)
            .ToListAsync(ct);
        return [.. rows.Select(ToView)];
    }

    public Task<IReadOnlyList<Booking>> ListActiveFutureForUserOfTypeAsync(
        Guid userId, string typeCode, DateTimeOffset now, CancellationToken ct) => throw new NotImplementedException();

    public void Add(Booking booking) => db.Set<BookingRecord>().Add(BookingMapper.ToRecord(booking));

    public void Update(Booking booking) =>
        BookingMapper.Apply(booking, db.Set<BookingRecord>().Local.Single(record => record.Id == booking.Id));

    private static BookingView ToView(BookingRow row)
    {
        var booking = BookingMapper.ToDomain(row.Booking);
        return new BookingView(
            booking,
            ResourceMapper.ToDomain(row.Resource),
            booking.ForUserId is { } forUserId ? new UserSummary(forUserId, row.ForUserName!) : null,
            new UserSummary(booking.MadeByUserId, row.MadeByName),
            booking.CancelledByUserId is { } cancelledBy ? new UserSummary(cancelledBy, row.CancelledByName!) : null);
    }
}
