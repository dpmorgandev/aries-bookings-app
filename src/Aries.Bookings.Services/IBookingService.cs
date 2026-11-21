using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Services;

public interface IBookingService
{
    /// <summary>BOOK-6: a Member gets their own only; another <c>UserId</c> is <c>Forbidden</c>.</summary>
    Task<Result<Page<BookingView>>> ListAsync(Actor actor, BookingQuery query, CancellationToken ct);

    /// <summary>Owner or Admin; anyone else is <c>Forbidden</c>.</summary>
    Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct);

    /// <summary>BOOK-2 and RES-2 collected, then BOOK-1 (409 with BOOK-9's alternatives); one <c>booking.created</c> entry (AUDIT-1).</summary>
    Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct);

    /// <summary>BOOK-5: every rule re-checked as if new, the booking itself ignored; one <c>booking.changed</c> entry.</summary>
    Task<Result<BookingView>> ChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct);

    /// <summary>BOOK-4 (a block is lifted the same way); one <c>booking.cancelled</c> or <c>block.cancelled</c> entry.</summary>
    Task<Result<BookingView>> CancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct);

    /// <summary>CON-9: an admin approves a pending booking (200, now Active); one <c>booking.approved</c> entry.</summary>
    Task<Result<BookingView>> ApproveAsync(Actor actor, Guid id, string? reason, CancellationToken ct);

    /// <summary>CON-9: an admin rejects a pending booking with a reason, freeing its slot; one <c>booking.rejected</c> entry with the reason.</summary>
    Task<Result<BookingView>> RejectAsync(Actor actor, Guid id, string reason, CancellationToken ct);

    /// <summary>
    /// Assistant C2 (<c>propose_booking</c>): <see cref="CreateAsync"/>'s every check, the same violations (BOOK-1 with
    /// BOOK-9's alternatives included), and on success the booking that would be made. Nothing is saved, no audit entry.
    /// </summary>
    Task<Result<BookingView>> PreviewCreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct);

    /// <summary>Assistant C2 (<c>propose_booking_change</c>, AGENT-7): <see cref="ChangeAsync"/>'s every check; the changed booking, nothing saved.</summary>
    Task<Result<BookingView>> PreviewChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct);

    /// <summary>Assistant C2 (<c>propose_cancellation</c>, AGENT-7): <see cref="CancelAsync"/>'s every check; the booking as it stands, nothing saved.</summary>
    Task<Result<BookingView>> PreviewCancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct);

    /// <summary>RES-3: only resources free and allowed for the slot, by seats ascending.</summary>
    Task<Result<IReadOnlyList<AvailableResource>>> SearchAvailabilityAsync(Actor actor, AvailabilityQuery query, CancellationToken ct);

    /// <summary>
    /// RES-5 (data-model C5): with clashes and <c>CancelClashes</c> false, a BOOK-1 conflict listing them and nothing
    /// written; with true, the clashes cancelled with the block's reason and the block inserted in one save.
    /// </summary>
    Task<Result<BlockCreation>> CreateBlockAsync(Actor actor, Guid resourceId, BlockDetails details, CancellationToken ct);
}
