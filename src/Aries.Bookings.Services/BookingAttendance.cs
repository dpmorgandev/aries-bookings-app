using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>
/// BOOK-7's check-in and auto-release and BOOK-8's invite read: the use cases about whether a booking is turned up
/// to, each following architecture C7 (load, one reading of the clock, the domain call, the change and its audit
/// entry staged, the one save).
/// </summary>
internal sealed class BookingAttendance(
    IBookingRepository bookings,
    IUserRepository users,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    BookingWrites writes)
{
    private const string NotCheckedInReason = "Not checked in within 15 min";

    public async Task<Result<BookingView>> CheckInAsync(Actor actor, Guid id, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<BookingView>.Failure(forbidden);
        }

        var current = await bookings.GetByIdAsync(id, ct);
        if (current is null)
        {
            return BookingWrites.UnknownBooking<BookingView>(id);
        }

        if (!IsOwner(actor, current.Booking))
        {
            return Result<BookingView>.Failure(new RuleViolation(
                RuleIds.Book4,
                ViolationKind.Forbidden,
                "This booking belongs to someone else, so only its booker can check in to it."));
        }

        var checkedIn = current.Booking.CheckIn(current.Resource, now);
        if (!checkedIn.IsSuccess)
        {
            return Result<BookingView>.Failure([.. checkedIn.Violations]);
        }

        bookings.Update(checkedIn.Value);
        auditLog.Add(AuditEntries.For(actor, now, BookingAudit.Target("checked_in", checkedIn.Value), BookingAudit.Changed(current.Booking, checkedIn.Value)));
        await unitOfWork.SaveChangesAsync(ct);
        return Result<BookingView>.Success(current with { Booking = checkedIn.Value });
    }

    public async Task<Result<IReadOnlyList<Guid>>> ReleaseDueAsync(Actor actor, CancellationToken ct)
    {
        if (!actor.IsSystem)
        {
            return Result<IReadOnlyList<Guid>>.Failure(new RuleViolation(RuleIds.User2, ViolationKind.Forbidden, SignedDetails.SystemOnly));
        }

        var now = clock.GetUtcNow();
        var released = new List<Guid>();
        foreach (var due in await bookings.ListDueForReleaseAsync(now, ct))
        {
            var freed = due.Booking.Release(due.Resource, now);
            if (!freed.IsSuccess)
            {
                return Result<IReadOnlyList<Guid>>.Failure([.. freed.Violations]);
            }

            bookings.Update(freed.Value);
            auditLog.Add(AuditEntries.For(
                actor, now, BookingAudit.Target("released", freed.Value), BookingAudit.Changed(due.Booking, freed.Value), NotCheckedInReason));
            await writes.Catering.CancelWithBookingAsync(actor, due.Booking.Id, due.Booking.ResourceId, NotCheckedInReason, now, ct);
            released.Add(due.Booking.Id);
        }

        return released.Count == 0 || await TrySaveReleasesAsync(ct)
            ? Result<IReadOnlyList<Guid>>.Success(released)
            : Result<IReadOnlyList<Guid>>.Failure(new RuleViolation(
                RuleIds.Book7,
                ViolationKind.Conflict,
                "A booking changed while the release ran, so nothing was released. The next run tries again."));
    }

    public async Task<Result<BookingView>> GetForInviteAsync(Actor actor, Guid id, CancellationToken ct)
    {
        var view = await bookings.GetByIdAsync(id, ct);
        if (view is null)
        {
            return BookingWrites.UnknownBooking<BookingView>(id);
        }

        if (view.Booking.Kind == BookingKind.Block)
        {
            return Result<BookingView>.Failure(new RuleViolation(
                RuleIds.Book8,
                ViolationKind.NotFound,
                $"Booking {id} is a block, and a block has no invite. Download the invite for a booking instead."));
        }

        return BookingWrites.MayAct(actor, view.Booking)
            ? Result<BookingView>.Success(view)
            : Result<BookingView>.Failure(BookingWrites.NotYoursToAct("download the invite for"));
    }

    /// <summary>BOOK-7: only the booking's for user or its booker checks in; an admin who is neither is not the owner.</summary>
    private static bool IsOwner(Actor actor, Booking booking) => booking.ForUserId == actor.UserId || booking.MadeByUserId == actor.UserId;

    /// <summary>The release run's one save; false when a booking changed under it (a stale xmin), so the next run decides again.</summary>
    private async Task<bool> TrySaveReleasesAsync(CancellationToken ct)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return true;
        }
        catch (PersistenceConflictException conflict) when (conflict.Reason == ConflictReason.Concurrency)
        {
            return false;
        }
    }
}
