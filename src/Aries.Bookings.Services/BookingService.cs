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

    public async Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct)
    {
        var view = await bookings.GetByIdAsync(id, ct);
        if (view is null)
        {
            return BookingWrites.UnknownBooking<BookingView>(id);
        }

        return MayAct(actor, view.Booking) ? Result<BookingView>.Success(view) : Result<BookingView>.Failure(NotYoursToAct("view"));
    }

    public async Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ActiveUserAsync(actor, ct) is not { } maker)
        {
            return Result<BookingView>.Failure(ActorChecks.Deactivated);
        }

        var forUser = await writes.ForUserAsync(actor, maker, details.ForUserId, ct);
        if (!forUser.IsSuccess)
        {
            return Result<BookingView>.Failure([.. forUser.Violations]);
        }

        if (await resources.GetByIdAsync(resourceId, ct) is not { } resource)
        {
            return UnknownResource<BookingView>(resourceId);
        }

        var item = await catering.FindItemAsync(details.Catering, ct);
        if (details.Catering is not null && item is null)
        {
            return UnknownItem<BookingView>(details.Catering.ItemId);
        }

        var writing = new Writing(actor, maker, forUser.Value, resource, null, item, details, now);
        return await UnderUserLockAsync(writing, PlaceAsync, ct);
    }

    public async Task<Result<BookingView>> ChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ActiveUserAsync(actor, ct) is not { } maker)
        {
            return Result<BookingView>.Failure(ActorChecks.Deactivated);
        }

        var current = await bookings.GetByIdAsync(id, ct);
        if (current is null)
        {
            return BookingWrites.UnknownBooking<BookingView>(id);
        }

        if (!MayAct(actor, current.Booking))
        {
            return Result<BookingView>.Failure(NotYoursToAct("change"));
        }

        var item = await catering.FindItemAsync(details.Catering, ct);
        if (details.Catering is not null && item is null)
        {
            return UnknownItem<BookingView>(details.Catering.ItemId);
        }

        var forUser = (current.Booking.ForUserId is { } forUserId ? await users.GetByIdAsync(forUserId, ct) : null) ?? maker;
        var writing = new Writing(actor, maker, forUser, current.Resource, current, item, details, now);
        return await UnderUserLockAsync(writing, ReplaceAsync, ct);
    }

    public async Task<Result<BookingView>> CancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ActiveUserAsync(actor, ct) is not { } user)
        {
            return Result<BookingView>.Failure(ActorChecks.Deactivated);
        }

        var current = await bookings.GetByIdAsync(id, ct);
        if (current is null)
        {
            return BookingWrites.UnknownBooking<BookingView>(id);
        }

        var cancelled = current.Booking.Cancel(actor.UserId, actor.Role, reason, now);
        if (!cancelled.IsSuccess)
        {
            return Result<BookingView>.Failure([.. cancelled.Violations]);
        }

        StageCancellation(actor, current.Booking, cancelled.Value, now);
        var cateringView = await catering.CancelWithBookingAsync(
            actor, id, current.Booking.ResourceId, cancelled.Value.CancellationReason, now, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result<BookingView>.Success(current with { Booking = cancelled.Value, CancelledBy = BookingWrites.Summary(user), Catering = cateringView ?? current.Catering });
    }

    public Task<Result<BookingView>> ApproveAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        writes.DecideAsync(actor, id, "approved", (booking, now) => booking.Approve(actor.UserId, now), reason, ct);

    public Task<Result<BookingView>> RejectAsync(Actor actor, Guid id, string reason, CancellationToken ct) =>
        writes.DecideAsync(actor, id, "rejected", (booking, now) => booking.Reject(actor.UserId, now), reason, ct);

    public Task<Result<BookingView>> PreviewCreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BookingView>> PreviewChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BookingView>> PreviewCancelAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        throw new NotImplementedException();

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

    private async Task<Result<BookingView>> PlaceAsync(Writing writing, CancellationToken ct)
    {
        var (_, maker, forUser, resource, _, _, details, now) = writing;
        var held = await bookings.ListActiveFutureForUserOfTypeAsync(forUser.Id, resource.TypeCode, now, ct);
        var rules = await constraints.EffectiveForAsync(resource, ct);
        var id = Guid.CreateVersion7(now);
        var created = Booking.Create(id, resource, forUser, maker.Id, details.Start, details.End, details.Attendees, details.Title, rules, held, now);
        var plan = await catering.PlanAsync(null, id, resource, details.Start, details.Catering, writing.Item, now, ct);
        var asked = new AskedSlot(resource, forUser, details.Start, details.End, details.Attendees, id, held);
        return await writes.CommitAsync(writing, created, plan, asked, ct);
    }

    private async Task<Result<BookingView>> ReplaceAsync(Writing writing, CancellationToken ct)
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
        return await writes.CommitAsync(writing, changed, plan, asked, ct);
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
