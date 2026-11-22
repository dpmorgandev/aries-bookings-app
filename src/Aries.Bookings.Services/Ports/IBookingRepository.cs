using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Services.Ports;

/// <summary>The <c>bookings</c> table, blocks included (data-model C4, C6). Reads come back with their resource and people (one query, no N+1).</summary>
public interface IBookingRepository
{
    /// <summary>Tracked, so a later <see cref="Update"/> changes this very record and the <c>xmin</c> check sees what was read.</summary>
    Task<BookingView?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>BOOK-6: filtered, sorted and paged in the database.</summary>
    Task<Page<BookingView>> ListAsync(BookingQuery query, CancellationToken ct);

    /// <summary>
    /// BOOK-1, BOOK-9, RES-3, RES-5: the active bookings and blocks on these resources whose <c>[Start, OccupiedUntil)</c>
    /// overlaps <c>[from, to)</c> (<c>StartsAt &lt; to &amp;&amp; OccupiedUntil &gt; from</c>, data-model C11).
    /// </summary>
    Task<IReadOnlyList<BookingView>> ListActiveOverlappingAsync(
        IReadOnlyCollection<Guid> resourceIds, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    /// <summary>
    /// UTIL-1, UTIL-3, UTIL-4 (data-model C9): in one query, the rows of both kinds on these resources with status
    /// <c>Confirmed</c> and <c>starts_at &lt; to AND ends_at &gt; from</c>.
    /// </summary>
    Task<IReadOnlyList<Booking>> ListConfirmedOverlappingAsync(
        IReadOnlyCollection<Guid> resourceIds, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    /// <summary>RES-2: the active bookings on the resource that start after <paramref name="now"/>.</summary>
    Task<IReadOnlyList<BookingView>> ListFutureActiveAsync(Guid resourceId, DateTimeOffset now, CancellationToken ct);

    /// <summary>
    /// CON-8: the bookings for <paramref name="userId"/> on resources of <paramref name="typeCode"/> that are active and
    /// start after <paramref name="now"/> (index <c>(for_user_id, starts_at)</c>, data-model C6).
    /// </summary>
    Task<IReadOnlyList<Booking>> ListActiveFutureForUserOfTypeAsync(Guid userId, string typeCode, DateTimeOffset now, CancellationToken ct);

    /// <summary>
    /// BOOK-7's auto-release (api-contract C8.6.1): the <c>Confirmed</c> bookings (not blocks) on rooms with
    /// <c>checked_in_at</c> null that are still running: start + 15 minutes &lt; <paramref name="now"/> &lt; end, strictly
    /// (C8.6.1.3); an ended booking is never listed. Tracked, as
    /// <see cref="GetByIdAsync"/>, so a later <see cref="Update"/> changes these very records.
    /// </summary>
    Task<IReadOnlyList<BookingView>> ListDueForReleaseAsync(DateTimeOffset now, CancellationToken ct);

    /// <summary>Stages the insert; the use case's one <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
    void Add(Booking booking);

    /// <summary>Stages the change onto the stored row; the use case's one save writes it.</summary>
    void Update(Booking booking);
}
