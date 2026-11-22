using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Domain.Utilisation;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>
/// The booking use cases (BOOK-1..6, BOOK-9, BOOK-10, RES-3, RES-4, RES-5, CON-1..9). Each write follows architecture
/// C7: load, one reading of the clock, the domain call, stage the change and its audit entries, then the one save.
/// </summary>
public sealed class BookingService(
    IBookingRepository bookings,
    IResourceRepository resources,
    IUserRepository users,
    IConstraintRepository constraints,
    ICateringItemRepository cateringItems,
    ICateringOrderRepository cateringOrders,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IBookingService
{
    private readonly BookingWrites writes = new(
        bookings,
        users,
        auditLog,
        unitOfWork,
        clock,
        new BookingCatering(cateringItems, cateringOrders, constraints, auditLog),
        new BookingConflicts(bookings, resources, constraints));

    private BookingCatering catering => writes.Catering;

    private BookingConflicts conflicts => writes.Conflicts;

    /// <summary>A booking service with no constraints and no catering: only BOOK-2, RES-2 and CON-5's seats apply.</summary>
    public BookingService(
        IBookingRepository bookings, IResourceRepository resources, IUserRepository users, IAuditLog auditLog, IUnitOfWork unitOfWork, TimeProvider clock)
        : this(
            bookings,
            resources,
            users,
            NoConstraintsOrCatering.Instance,
            NoConstraintsOrCatering.Instance,
            NoConstraintsOrCatering.Instance,
            auditLog,
            unitOfWork,
            clock)
    {
    }

    public async Task<Result<Page<BookingView>>> ListAsync(Actor actor, BookingQuery query, CancellationToken ct)
    {
        if (actor.Role != Role.Admin && query.UserId is { } userId && userId != actor.UserId)
        {
            return Result<Page<BookingView>>.Failure(NotYours("Only an admin can list another user's bookings. Remove userId, or sign in as an Admin."));
        }

        var now = clock.GetUtcNow();
        var allowed = (actor.Role == Role.Admin ? query : query with { UserId = actor.UserId }) with { Now = now };
        return Result<Page<BookingView>>.Success(await bookings.ListAsync(allowed, ct));
    }

    public Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct) => ReadAsync(actor, id, "view", ct);

    public async Task<Result<BookingView>> GetForInviteAsync(Actor actor, Guid id, CancellationToken ct)
    {
        var read = await ReadAsync(actor, id, "download the invite for", ct);
        return read.IsSuccess && read.Value.Booking.Kind == BookingKind.Block
            ? Result<BookingView>.Failure(new RuleViolation(
                RuleIds.Book8,
                ViolationKind.NotFound,
                $"Booking {id} is a block, and a block has no invite. Download the invite for a booking instead."))
            : read;
    }

    public async Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct)
    {
        var writing = await BeginCreateAsync(actor, resourceId, details, ct);
        return writing.IsSuccess
            ? await UnderUserLockAsync(writing.Value, (placing, token) => PlaceAsync(placing, writes.CommitAsync, token), ct)
            : Result<BookingView>.Failure([.. writing.Violations]);
    }

    public async Task<Result<BookingView>> ChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct)
    {
        var writing = await BeginChangeAsync(actor, id, details, ct);
        return writing.IsSuccess
            ? await UnderUserLockAsync(writing.Value, (replacing, token) => ReplaceAsync(replacing, writes.CommitAsync, token), ct)
            : Result<BookingView>.Failure([.. writing.Violations]);
    }

    public async Task<Result<BookingView>> CancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var asked = await BeginCancelAsync(actor, id, reason, now, ct);
        if (!asked.IsSuccess)
        {
            return Result<BookingView>.Failure([.. asked.Violations]);
        }

        var (user, current, cancelled) = asked.Value;
        StageCancellation(actor, current.Booking, cancelled, now);
        var cateringView = await catering.CancelWithBookingAsync(actor, id, current.Booking.ResourceId, cancelled.CancellationReason, now, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result<BookingView>.Success(current with { Booking = cancelled, CancelledBy = BookingWrites.Summary(user), Catering = cateringView ?? current.Catering });
    }

    public Task<Result<BookingView>> ApproveAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        writes.DecideAsync(actor, id, "approved", (booking, now) => booking.Approve(actor.UserId, now), reason, ct);

    public Task<Result<BookingView>> RejectAsync(Actor actor, Guid id, string reason, CancellationToken ct) =>
        writes.DecideAsync(actor, id, "rejected", (booking, now) => booking.Reject(actor.UserId, now), reason, ct);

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
            await catering.CancelWithBookingAsync(actor, due.Booking.Id, due.Booking.ResourceId, NotCheckedInReason, now, ct);
            released.Add(due.Booking.Id);
        }

        return released.Count == 0 || await TrySaveReleasesAsync(ct)
            ? Result<IReadOnlyList<Guid>>.Success(released)
            : Result<IReadOnlyList<Guid>>.Failure(new RuleViolation(
                RuleIds.Book7,
                ViolationKind.Conflict,
                "A booking changed while the release ran, so nothing was released. The next run tries again."));
    }

    public async Task<Result<BookingView>> PreviewCreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct)
    {
        var writing = await BeginCreateAsync(actor, resourceId, details, ct);
        return writing.IsSuccess
            ? await PlaceAsync(writing.Value, writes.PreviewAsync, ct)
            : Result<BookingView>.Failure([.. writing.Violations]);
    }

    public async Task<Result<BookingView>> PreviewChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct)
    {
        var writing = await BeginChangeAsync(actor, id, details, ct);
        return writing.IsSuccess
            ? await ReplaceAsync(writing.Value, writes.PreviewAsync, ct)
            : Result<BookingView>.Failure([.. writing.Violations]);
    }

    public async Task<Result<BookingView>> PreviewCancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct)
    {
        var asked = await BeginCancelAsync(actor, id, reason, clock.GetUtcNow(), ct);
        return asked.IsSuccess ? Result<BookingView>.Success(asked.Value.Current) : Result<BookingView>.Failure([.. asked.Violations]);
    }

    public async Task<Result<IReadOnlyList<AvailableResource>>> SearchAvailabilityAsync(
        Actor actor, AvailabilityQuery query, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var fitting = (await resources.ListActiveOfTypeAsync(query.TypeCode, ct))
            .Where(resource => (resource.Seats ?? 0) >= (query.Attendees ?? 0) && query.Features.IsSubsetOf(resource.Features))
            .ToList();
        if (fitting.Count == 0 || await users.GetByIdAsync(actor.UserId, ct) is not { } user)
        {
            return Result<IReadOnlyList<AvailableResource>>.Success([]);
        }

        var rules = await constraints.EffectiveForAsync(fitting, query.TypeCode, ct);
        var held = await bookings.ListActiveFutureForUserOfTypeAsync(user.Id, query.TypeCode, now, ct);
        var longestBuffer = rules.Values.Select(set => set.BufferMinutes).Max();
        var busy = (await bookings.ListActiveOverlappingAsync(
            [.. fitting.Select(resource => resource.Id)], query.Start, EndPlusBuffer(query.End, longestBuffer), ct)).Select(view => view.Booking).ToList();

        bool IsOffered(Resource resource) =>
            !busy.Any(other => other.ResourceId == resource.Id
                && other.Start < EndPlusBuffer(query.End, rules[resource.Id].BufferMinutes) && other.OccupiedUntil > query.Start)
            && rules[resource.Id].Check(new BookingRequest(Guid.Empty, resource, user, query.Start, query.End, query.Attendees, held, now)).Count == 0;

        var cateringRules = await constraints.GetForTypeAsync(ResourceTypeCodes.Catering, ct);
        var offered = fitting
            .Where(IsOffered)
            .OrderBy(resource => resource.Seats)
            .ThenBy(resource => resource.Name, StringComparer.Ordinal)
            .ToList();
        return Result<IReadOnlyList<AvailableResource>>.Success(
        [
            .. offered.Select(resource => new AvailableResource(
                resource, RightSized(resource, query, offered), rules[resource.Id].Describe(resource, cateringRules))),
        ]);
    }

    public async Task<Result<BlockCreation>> CreateBlockAsync(Actor actor, Guid resourceId, BlockDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ActiveUserAsync(actor, ct) is not { } user)
        {
            return Result<BlockCreation>.Failure(ActorChecks.Deactivated);
        }

        var resource = await resources.GetByIdAsync(resourceId, ct);
        if (resource is null)
        {
            return UnknownResource<BlockCreation>(resourceId);
        }

        var created = Booking.CreateBlock(Guid.CreateVersion7(now), resource, user.Id, details.Start, details.End, details.Reason, now);
        if (!created.IsSuccess)
        {
            return Result<BlockCreation>.Failure([.. created.Violations]);
        }

        var block = created.Value;
        var clashes = await conflicts.ListClashesAsync(block, ct);
        if (clashes.Count > 0 && !details.CancelClashes)
        {
            return BlockClashed(resource, clashes);
        }

        var lifted = await LiftClashesAsync(actor, user, clashes, details.Reason, now, ct);
        if (!lifted.IsSuccess)
        {
            return Result<BlockCreation>.Failure([.. lifted.Violations]);
        }

        bookings.Add(block);
        auditLog.Add(AuditEntries.For(actor, now, BookingAudit.Target("created", block), BookingAudit.Created(block), details.Reason));
        return await writes.TrySaveAsync(ct)
            ? Result<BlockCreation>.Success(new BlockCreation(new BookingView(block, resource, null, BookingWrites.Summary(user), null), lifted.Value))
            : BlockClashed(resource, await conflicts.ListClashesAsync(block, ct));
    }

    /// <summary>UTIL-4's nudge: only when the search says how many people come, and from the resources free and allowed for the slot.</summary>
    private static Resource? RightSized(Resource resource, AvailabilityQuery query, IReadOnlyList<Resource> offered) =>
        query.Attendees is { } attendees ? UtilisationCalculator.SmallerAlternative(resource, attendees, query.Features, offered) : null;

    /// <summary>CON-7: the end plus the turnaround, held at the last instant when a far-future end would overflow (RES-3).</summary>
    private static DateTimeOffset EndPlusBuffer(DateTimeOffset end, int bufferMinutes) =>
        end > DateTimeOffset.MaxValue.AddMinutes(-bufferMinutes) ? DateTimeOffset.MaxValue : end.AddMinutes(bufferMinutes);

    /// <summary>A booking for its owner or an admin; <paramref name="verb"/> completes BOOK-4's refusal (api-contract C2.8's <c>{verb}</c>).</summary>
    private async Task<Result<BookingView>> ReadAsync(Actor actor, Guid id, string verb, CancellationToken ct)
    {
        var view = await bookings.GetByIdAsync(id, ct);
        if (view is null)
        {
            return BookingWrites.UnknownBooking<BookingView>(id);
        }

        return MayAct(actor, view.Booking) ? Result<BookingView>.Success(view) : Result<BookingView>.Failure(NotYoursToAct(verb));
    }

    private const string NotCheckedInReason = "Not checked in within 15 min";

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

    private static bool MayAct(Actor actor, Booking booking) => actor.Role == Role.Admin || booking.ForUserId == actor.UserId;

    private static RuleViolation NotYours(string message) => new(RuleIds.Book4, ViolationKind.Forbidden, message);

    private static RuleViolation NotYoursToAct(string verb) => NotYours(
        $"This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.");

    private static Result<T> UnknownResource<T>(Guid id) => Result<T>.Failure(new RuleViolation(
        RuleIds.Res1,
        ViolationKind.NotFound,
        $"No resource {id} exists. Check the id, or pick the resource from the resources list."));

    private static Result<T> UnknownItem<T>(Guid id) => Result<T>.Failure(new RuleViolation(
        RuleIds.Res4,
        ViolationKind.NotFound,
        $"No catering item {id} exists. Check the id, or pick the item from the menu."));

    private static Result<BlockCreation> BlockClashed(Resource resource, IReadOnlyList<BookingView> clashes) =>
        Result<BlockCreation>.Failure(new RuleViolation(
            RuleIds.Book1,
            ViolationKind.Conflict,
            clashes.Count == 1
                ? $"1 booking on {resource.Name} clashes with this block. Cancel it with the block's reason, or pick another period."
                : $"{clashes.Count} bookings on {resource.Name} clash with this block. Cancel them with the block's reason, or pick another period.",
            new Dictionary<string, object?> { ["clashingBookings"] = clashes }));

    /// <summary>
    /// CON-8 (Q14, architecture C7): begin the transaction, lock the for user's row, then run the use case, which counts
    /// their bookings only now. Whatever the use case refuses, the lock is let go at once.
    /// </summary>
    private async Task<Result<BookingView>> UnderUserLockAsync(
        Writing writing, Func<Writing, CancellationToken, Task<Result<BookingView>>> useCase, CancellationToken ct)
    {
        await unitOfWork.BeginAsync(ct);
        await users.LockAsync(writing.ForUser.Id, ct);
        var result = await useCase(writing, ct);
        if (!result.IsSuccess)
        {
            await unitOfWork.RollbackAsync(ct);
        }

        return result;
    }

    /// <summary>What a create or change does once its own checks are done: <see cref="BookingWrites.CommitAsync"/> saves, <see cref="BookingWrites.PreviewAsync"/> only answers.</summary>
    private delegate Task<Result<BookingView>> Finish(
        Writing writing, Result<Booking> booking, CateringPlan plan, AskedSlot asked, CancellationToken ct);

    private sealed record Cancelling(User User, BookingView Current, Booking Cancelled);

    /// <summary>The checks a create and its preview share: the actor, who it is for (BOOK-10), the resource and the catering item.</summary>
    private async Task<Result<Writing>> BeginCreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ActiveUserAsync(actor, ct) is not { } maker)
        {
            return Result<Writing>.Failure(ActorChecks.Deactivated);
        }

        var forUser = await writes.ForUserAsync(actor, maker, details.ForUserId, ct);
        if (!forUser.IsSuccess)
        {
            return Result<Writing>.Failure([.. forUser.Violations]);
        }

        if (await resources.GetByIdAsync(resourceId, ct) is not { } resource)
        {
            return UnknownResource<Writing>(resourceId);
        }

        var item = await catering.FindItemAsync(details.Catering, ct);
        return details.Catering is not null && item is null
            ? UnknownItem<Writing>(details.Catering.ItemId)
            : Result<Writing>.Success(new Writing(actor, maker, forUser.Value, resource, null, item, details, now));
    }

    /// <summary>The checks a change and its preview share: the actor, the booking, BOOK-4's ownership and the catering item.</summary>
    private async Task<Result<Writing>> BeginChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ActiveUserAsync(actor, ct) is not { } maker)
        {
            return Result<Writing>.Failure(ActorChecks.Deactivated);
        }

        var current = await bookings.GetByIdAsync(id, ct);
        if (current is null)
        {
            return BookingWrites.UnknownBooking<Writing>(id);
        }

        if (!MayAct(actor, current.Booking))
        {
            return Result<Writing>.Failure(NotYoursToAct("change"));
        }

        var item = await catering.FindItemAsync(details.Catering, ct);
        if (details.Catering is not null && item is null)
        {
            return UnknownItem<Writing>(details.Catering.ItemId);
        }

        var forUser = (current.Booking.ForUserId is { } forUserId ? await users.GetByIdAsync(forUserId, ct) : null) ?? maker;
        return Result<Writing>.Success(new Writing(actor, maker, forUser, current.Resource, current, item, details, now));
    }

    /// <summary>The checks a cancellation and its preview share: the actor, the booking, and BOOK-4's rules in the domain's <c>Cancel</c>.</summary>
    private async Task<Result<Cancelling>> BeginCancelAsync(Actor actor, Guid id, string? reason, DateTimeOffset now, CancellationToken ct)
    {
        if (await users.ActiveUserAsync(actor, ct) is not { } user)
        {
            return Result<Cancelling>.Failure(ActorChecks.Deactivated);
        }

        var current = await bookings.GetByIdAsync(id, ct);
        if (current is null)
        {
            return BookingWrites.UnknownBooking<Cancelling>(id);
        }

        var cancelled = current.Booking.Cancel(actor.UserId, actor.Role, reason, now);
        return cancelled.IsSuccess
            ? Result<Cancelling>.Success(new Cancelling(user, current, cancelled.Value))
            : Result<Cancelling>.Failure([.. cancelled.Violations]);
    }

    private async Task<Result<BookingView>> PlaceAsync(Writing writing, Finish finish, CancellationToken ct)
    {
        var (_, maker, forUser, resource, _, _, details, now) = writing;
        var held = await bookings.ListActiveFutureForUserOfTypeAsync(forUser.Id, resource.TypeCode, now, ct);
        var rules = await constraints.EffectiveForAsync(resource, ct);
        var id = Guid.CreateVersion7(now);
        var created = Booking.Create(id, resource, forUser, maker.Id, details.Start, details.End, details.Attendees, details.Title, rules, held, now);
        var plan = await catering.PlanAsync(null, id, resource, details.Start, details.Catering, writing.Item, now, ct);
        var asked = new AskedSlot(resource, forUser, details.Start, details.End, details.Attendees, id, held);
        return await finish(writing, created, plan, asked, ct);
    }

    private async Task<Result<BookingView>> ReplaceAsync(Writing writing, Finish finish, CancellationToken ct)
    {
        var (_, _, forUser, resource, current, _, details, now) = writing;
        var held = await bookings.ListActiveFutureForUserOfTypeAsync(forUser.Id, resource.TypeCode, now, ct);
        var rules = await constraints.EffectiveForAsync(resource, ct);
        var changed = current!.Booking.Change(resource, forUser, details.Start, details.End, details.Attendees, details.Title, rules, held, now);
        if (!changed.IsSuccess && changed.Violations[0].Kind != ViolationKind.BusinessRule)
        {
            return Result<BookingView>.Failure([.. changed.Violations]);
        }

        var existing = await catering.ActiveOrderAsync(current.Booking.Id, ct);
        var plan = await catering.PlanAsync(existing, current.Booking.Id, resource, details.Start, details.Catering, writing.Item, now, ct);
        var asked = new AskedSlot(resource, forUser, details.Start, details.End, details.Attendees, current.Booking.Id, held);
        return await finish(writing, changed, plan, asked, ct);
    }

    private void StageCancellation(Actor actor, Booking before, Booking cancelled, DateTimeOffset now)
    {
        bookings.Update(cancelled);
        auditLog.Add(AuditEntries.For(
            actor, now, BookingAudit.Target("cancelled", cancelled), BookingAudit.Changed(before, cancelled), cancelled.CancellationReason));
    }

    /// <summary>RES-5: cancels each clashing row, and its catering, with the block's reason, staged in the same save as the block.</summary>
    private async Task<Result<IReadOnlyList<BookingView>>> LiftClashesAsync(
        Actor actor, User user, IReadOnlyList<BookingView> clashes, string reason, DateTimeOffset now, CancellationToken ct)
    {
        var lifted = new List<BookingView>();
        foreach (var clash in clashes)
        {
            var cancelled = clash.Booking.Cancel(actor.UserId, actor.Role, reason, now);
            if (!cancelled.IsSuccess)
            {
                return Result<IReadOnlyList<BookingView>>.Failure([.. cancelled.Violations]);
            }

            StageCancellation(actor, clash.Booking, cancelled.Value, now);
            var cateringView = await catering.CancelWithBookingAsync(actor, clash.Booking.Id, clash.Booking.ResourceId, reason, now, ct);
            lifted.Add(clash with { Booking = cancelled.Value, CancelledBy = BookingWrites.Summary(user), Catering = cateringView ?? clash.Catering });
        }

        return Result<IReadOnlyList<BookingView>>.Success(lifted);
    }
}
