using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>
/// In-memory <c>bookings</c>, blocks included, honouring each query as the database would (data-model C4, C11). Reads
/// come back as views built from the fake users and resources. Adds and updates are staged on <see cref="UnitOfWork"/>
/// and show only after its save.
/// </summary>
public sealed class FakeBookingRepository(FakeUserRepository users, FakeResourceRepository resources, params Booking[] bookings)
    : IBookingRepository
{
    private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    private readonly List<Booking> bookings = [.. bookings];
    private Booking? competitor;

    public FakeUnitOfWork UnitOfWork { get; init; } = new();

    /// <summary>The bookings as committed by the last save.</summary>
    public IReadOnlyList<Booking> Committed => bookings;

    public BookingQuery? LastQuery { get; private set; }

    /// <summary>
    /// BOOK-1's race (testing C6 T1a) in memory: <paramref name="uncommitted"/> is another request's row, invisible to
    /// every read until this use case tries its save, which the exclusion constraint then refuses (23P01). After that
    /// the row is committed and visible, as it would be once the other transaction commits.
    /// </summary>
    public void RaceWith(Booking uncommitted)
    {
        competitor = uncommitted;
        UnitOfWork.FailSaveWith = new PersistenceConflictException(ConflictReason.Overlap);
    }

    public Task<BookingView?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Visible().Where(booking => booking.Id == id).Select(View).SingleOrDefault());

    public Task<Page<BookingView>> ListAsync(BookingQuery query, CancellationToken ct)
    {
        LastQuery = query;
        var matching = Visible()
            .Where(booking => query.UserId is null || booking.ForUserId == query.UserId)
            .Where(booking => query.ResourceId is null || booking.ResourceId == query.ResourceId)
            .Where(booking => query.Kind is null || booking.Kind == query.Kind)
            .Where(booking => query.Statuses is null || query.Statuses.Contains(booking.Status))
            .Where(booking => query.TypeCode is null || ResourceOf(booking).TypeCode == query.TypeCode)
            .Where(booking => query.From is null || booking.Start >= LondonMidnight(query.From.Value))
            .Where(booking => query.To is null || booking.Start < LondonMidnight(query.To.Value.AddDays(1)));
        var sorted = (query.NewestFirst ? matching.OrderByDescending(booking => booking.Start) : matching.OrderBy(booking => booking.Start)).ToList();
        var items = sorted.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).Select(View).ToList();
        return Task.FromResult(new Page<BookingView>(items, query.PageNumber, query.PageSize, sorted.Count));
    }

    public Task<IReadOnlyList<BookingView>> ListActiveOverlappingAsync(
        IReadOnlyCollection<Guid> resourceIds, DateTimeOffset from, DateTimeOffset to, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<BookingView>>(
        [
            .. Visible()
                .Where(booking => booking.IsActive && resourceIds.Contains(booking.ResourceId))
                .Where(booking => booking.Start < to && booking.OccupiedUntil > from)
                .OrderBy(booking => booking.Start)
                .Select(View),
        ]);

    /// <summary>Each call to <see cref="ListConfirmedOverlappingAsync"/>: the resources and the UTC period asked (data-model C9's one load).</summary>
    public List<(IReadOnlyList<Guid> ResourceIds, DateTimeOffset From, DateTimeOffset To)> ConfirmedLoads { get; } = [];

    /// <summary>Data-model C9's load, as its query would answer: both kinds, <c>Confirmed</c> only, <c>start &lt; to &amp;&amp; end &gt; from</c>.</summary>
    public Task<IReadOnlyList<Booking>> ListConfirmedOverlappingAsync(
        IReadOnlyCollection<Guid> resourceIds, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        ConfirmedLoads.Add(([.. resourceIds.Order()], from, to));
        return Task.FromResult<IReadOnlyList<Booking>>(
        [
            .. Visible()
                .Where(booking => booking.Status == BookingStatus.Confirmed && resourceIds.Contains(booking.ResourceId))
                .Where(booking => booking.Start < to && booking.End > from)
                .OrderBy(booking => booking.Start),
        ]);
    }

    public Task<IReadOnlyList<BookingView>> ListFutureActiveAsync(Guid resourceId, DateTimeOffset now, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<BookingView>>(
        [
            .. Visible()
                .Where(booking => booking.IsActive && booking.ResourceId == resourceId && booking.Start > now)
                .OrderBy(booking => booking.Start)
                .Select(View),
        ]);

    /// <summary>CON-8's count, as the database's query would answer it; recorded on the unit of work as <c>count:&lt;user&gt;</c>.</summary>
    public Task<IReadOnlyList<Booking>> ListActiveFutureForUserOfTypeAsync(
        Guid userId, string typeCode, DateTimeOffset now, CancellationToken ct)
    {
        UnitOfWork.Events.Add($"count:{userId}");
        return Task.FromResult<IReadOnlyList<Booking>>(
        [
            .. Visible()
                .Where(booking => booking.IsActive && booking.ForUserId == userId && booking.Start > now)
                .Where(booking => ResourceOf(booking).TypeCode == typeCode)
                .OrderBy(booking => booking.Start),
        ]);
    }

    /// <summary>
    /// BOOK-7's due bookings, as the database's query would answer (api-contract C8.6.1): kind <c>Booking</c>, status
    /// <c>Confirmed</c>, on a room, not checked in, still running: start + 15 minutes &lt; <paramref name="now"/> &lt; end,
    /// strictly on both sides (C8.6.1.3).
    /// </summary>
    public Task<IReadOnlyList<BookingView>> ListDueForReleaseAsync(DateTimeOffset now, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<BookingView>>(
        [
            .. Visible()
                .Where(booking => booking.Kind == BookingKind.Booking && booking.Status == BookingStatus.Confirmed && booking.CheckedInAt is null)
                .Where(booking => ResourceOf(booking).TypeCode == Domain.Resources.ResourceTypeCodes.Room && booking.Start.AddMinutes(15) < now && now < booking.End)
                .OrderBy(booking => booking.Start)
                .Select(View),
        ]);

    public void Add(Booking booking) => UnitOfWork.Stage(() => bookings.Add(booking));

    public void Update(Booking booking) =>
        UnitOfWork.Stage(() => bookings[bookings.FindIndex(stored => stored.Id == booking.Id)] = booking);

    private static DateTimeOffset LondonMidnight(DateOnly date)
    {
        var local = date.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(local, London.GetUtcOffset(local)).ToUniversalTime();
    }

    /// <summary>The committed rows, and the race's competitor once the save it collides with has been tried.</summary>
    private IEnumerable<Booking> Visible()
    {
        if (competitor is not null && UnitOfWork.SaveCount > 0)
        {
            bookings.Add(competitor);
            competitor = null;
        }

        return bookings;
    }

    private Domain.Resources.Resource ResourceOf(Booking booking) =>
        resources.Committed.Single(resource => resource.Id == booking.ResourceId);

    private UserSummary Person(Guid id)
    {
        var user = users.Committed.Single(candidate => candidate.Id == id);
        return new UserSummary(user.Id, user.Name);
    }

    private BookingView View(Booking booking) => new(
        booking,
        ResourceOf(booking),
        booking.ForUserId is { } forUserId ? Person(forUserId) : null,
        Person(booking.MadeByUserId),
        booking.CancelledByUserId is { } cancelledBy ? Person(cancelledBy) : null);
}
