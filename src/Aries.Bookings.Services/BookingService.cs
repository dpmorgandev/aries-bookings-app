using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>
/// The booking use cases (BOOK-1..6, BOOK-9, RES-3, RES-5). Each write follows architecture C7: load, one reading of
/// the clock, the domain call, stage the change and its audit entry, then the one save.
/// </summary>
public sealed class BookingService(
    IBookingRepository bookings,
    IResourceRepository resources,
    IUserRepository users,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IBookingService
{
    /// <summary>CON-7's buffers belong to a later node; a new booking holds its slot to its end.</summary>
    private const int NoBuffer = 0;

    /// <summary>A booking asks for no features, so BOOK-9 keeps every feature of its resource optional.</summary>
    private static readonly IReadOnlySet<RoomFeature> NoFeatures = new HashSet<RoomFeature>();

    /// <summary>F5: the constraints (CON-1..9) and catering (RES-4) the booking use cases check and write.</summary>
    public BookingService(
        IBookingRepository bookings,
        IResourceRepository resources,
        IUserRepository users,
        IConstraintRepository constraints,
        ICateringItemRepository cateringItems,
        ICateringOrderRepository cateringOrders,
        IAuditLog auditLog,
        IUnitOfWork unitOfWork,
        TimeProvider clock)
        : this(bookings, resources, users, auditLog, unitOfWork, clock) => throw new NotImplementedException();

    public Task<Result<BookingView>> ApproveAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<BookingView>> RejectAsync(Actor actor, Guid id, string reason, CancellationToken ct) =>
        throw new NotImplementedException();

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
            return UnknownBooking<BookingView>(id);
        }

        return MayAct(actor, view.Booking) ? Result<BookingView>.Success(view) : Result<BookingView>.Failure(NotYoursToAct("view"));
    }

    public async Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ActiveUserAsync(actor, ct) is not { } user)
        {
            return Result<BookingView>.Failure(ActorChecks.Deactivated);
        }

        var resource = await resources.GetByIdAsync(resourceId, ct);
        if (resource is null)
        {
            return UnknownResource<BookingView>(resourceId);
        }

        var created = Booking.Create(
            Guid.CreateVersion7(now), resource, user.Id, user.Id, details.Start, details.End, details.Attendees, details.Title, NoBuffer, now);
        if (!created.IsSuccess)
        {
            return Result<BookingView>.Failure([.. created.Violations]);
        }

        var booking = created.Value;
        var clash = await FindClashAsync(booking, ct);
        if (clash is not null)
        {
            return await OverlapAsync<BookingView>(resource, booking, clash, now, ct);
        }

        bookings.Add(booking);
        auditLog.Add(AuditEntries.For(actor, now, BookingAudit.Target("created", booking), BookingAudit.Created(booking)));
        return await TrySaveAsync(ct)
            ? Result<BookingView>.Success(new BookingView(booking, resource, Summary(user), Summary(user), null))
            : await OverlapAsync<BookingView>(resource, booking, null, now, ct);
    }

    public async Task<Result<BookingView>> ChangeAsync(Actor actor, Guid id, BookingDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<BookingView>.Failure(forbidden);
        }

        var current = await bookings.GetByIdAsync(id, ct);
        if (current is null)
        {
            return UnknownBooking<BookingView>(id);
        }

        if (!MayAct(actor, current.Booking))
        {
            return Result<BookingView>.Failure(NotYoursToAct("change"));
        }

        var changed = current.Booking.Change(
            current.Resource, details.Start, details.End, details.Attendees, details.Title, current.Booking.BufferMinutes, now);
        if (!changed.IsSuccess)
        {
            return Result<BookingView>.Failure([.. changed.Violations]);
        }

        var booking = changed.Value;
        var clash = await FindClashAsync(booking, ct);
        if (clash is not null)
        {
            return await OverlapAsync<BookingView>(current.Resource, booking, clash, now, ct);
        }

        bookings.Update(booking);
        auditLog.Add(AuditEntries.For(actor, now, BookingAudit.Target("changed", booking), BookingAudit.Changed(current.Booking, booking)));
        return await TrySaveAsync(ct)
            ? Result<BookingView>.Success(current with { Booking = booking })
            : await OverlapAsync<BookingView>(current.Resource, booking, null, now, ct);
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
            return UnknownBooking<BookingView>(id);
        }

        var cancelled = current.Booking.Cancel(actor.UserId, actor.Role, reason, now);
        if (!cancelled.IsSuccess)
        {
            return Result<BookingView>.Failure([.. cancelled.Violations]);
        }

        StageCancellation(actor, current.Booking, cancelled.Value, now);
        await unitOfWork.SaveChangesAsync(ct);
        return Result<BookingView>.Success(current with { Booking = cancelled.Value, CancelledBy = Summary(user) });
    }

    public async Task<Result<IReadOnlyList<AvailableResource>>> SearchAvailabilityAsync(
        Actor actor, AvailabilityQuery query, CancellationToken ct)
    {
        var fitting = (await resources.ListActiveOfTypeAsync(query.TypeCode, ct))
            .Where(resource => (resource.Seats ?? 0) >= (query.Attendees ?? 0) && query.Features.IsSubsetOf(resource.Features))
            .ToList();
        var busy = await bookings.ListActiveOverlappingAsync([.. fitting.Select(resource => resource.Id)], query.Start, query.End, ct);
        var busyIds = busy.Select(view => view.Booking.ResourceId).ToHashSet();
        return Result<IReadOnlyList<AvailableResource>>.Success(
        [
            .. fitting
                .Where(resource => !busyIds.Contains(resource.Id))
                .OrderBy(resource => resource.Seats)
                .ThenBy(resource => resource.Name, StringComparer.Ordinal)
                .Select(resource => new AvailableResource(resource, null)),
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
        var clashes = await ListClashesAsync(block, ct);
        if (clashes.Count > 0 && !details.CancelClashes)
        {
            return BlockClashed(resource, block, clashes);
        }

        var lifted = LiftClashes(actor, user, clashes, details.Reason, now);
        if (!lifted.IsSuccess)
        {
            return Result<BlockCreation>.Failure([.. lifted.Violations]);
        }

        bookings.Add(block);
        auditLog.Add(AuditEntries.For(actor, now, BookingAudit.Target("created", block), BookingAudit.Created(block), details.Reason));
        return await TrySaveAsync(ct)
            ? Result<BlockCreation>.Success(new BlockCreation(new BookingView(block, resource, null, Summary(user), null), lifted.Value))
            : BlockClashed(resource, block, await ListClashesAsync(block, ct));
    }

    private static bool MayAct(Actor actor, Booking booking) => actor.Role == Role.Admin || booking.ForUserId == actor.UserId;

    private static UserSummary Summary(User user) => new(user.Id, user.Name);

    private static RuleViolation NotYours(string message) => new(RuleIds.Book4, ViolationKind.Forbidden, message);

    private static RuleViolation NotYoursToAct(string verb) => NotYours(
        $"This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.");

    private static Result<T> UnknownBooking<T>(Guid id) => Result<T>.Failure(new RuleViolation(
        RuleIds.Book4,
        ViolationKind.NotFound,
        $"No booking {id} exists. Check the id, or pick the booking from your bookings list."));

    private static Result<T> UnknownResource<T>(Guid id) => Result<T>.Failure(new RuleViolation(
        RuleIds.Res1,
        ViolationKind.NotFound,
        $"No resource {id} exists. Check the id, or pick the resource from the resources list."));

    private static Result<BlockCreation> BlockClashed(Resource resource, Booking block, IReadOnlyList<BookingView> clashes) =>
        Result<BlockCreation>.Failure(new RuleViolation(
            RuleIds.Book1,
            ViolationKind.Conflict,
            clashes.Count == 1
                ? $"1 booking on {resource.Name} clashes with this block. Cancel it with the block's reason, or pick another period."
                : $"{clashes.Count} bookings on {resource.Name} clash with this block. Cancel them with the block's reason, or pick another period.",
            new Dictionary<string, object?> { ["clashingBookings"] = clashes }));

    /// <summary>The active rows on the booking's resource that its slot (buffer included) overlaps.</summary>
    private Task<IReadOnlyList<BookingView>> ListClashesAsync(Booking booking, CancellationToken ct) =>
        bookings.ListActiveOverlappingAsync([booking.ResourceId], booking.Start, booking.OccupiedUntil, ct);

    private async Task<Booking?> FindClashAsync(Booking booking, CancellationToken ct) =>
        booking.FindClash((await ListClashesAsync(booking, ct)).Select(view => view.Booking));

    /// <summary>The one save; false when the database's exclusion constraint refused it (23P01, BOOK-1's backstop).</summary>
    private async Task<bool> TrySaveAsync(CancellationToken ct)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return true;
        }
        catch (PersistenceConflictException conflict) when (conflict.Reason == ConflictReason.Overlap)
        {
            return false;
        }
    }

    private void StageCancellation(Actor actor, Booking before, Booking cancelled, DateTimeOffset now)
    {
        bookings.Update(cancelled);
        auditLog.Add(AuditEntries.For(
            actor, now, BookingAudit.Target("cancelled", cancelled), BookingAudit.Changed(before, cancelled), cancelled.CancellationReason));
    }

    /// <summary>RES-5: cancels each clashing row with the block's reason, staged in the same save as the block.</summary>
    private Result<IReadOnlyList<BookingView>> LiftClashes(
        Actor actor, User user, IReadOnlyList<BookingView> clashes, string reason, DateTimeOffset now)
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
            lifted.Add(clash with { Booking = cancelled.Value, CancelledBy = Summary(user) });
        }

        return Result<IReadOnlyList<BookingView>>.Success(lifted);
    }

    /// <summary>
    /// BOOK-1's 409 (api-contract C2): names the clashing slot and carries BOOK-9's alternatives. With no
    /// <paramref name="clash"/> yet (the save lost a race, architecture C5.2) it reloads the row that won.
    /// </summary>
    private async Task<Result<T>> OverlapAsync<T>(Resource resource, Booking asked, Booking? clash, DateTimeOffset now, CancellationToken ct)
    {
        var held = clash ?? await FindClashAsync(asked, ct) ?? asked;
        var alternatives = await AlternativesAsync(resource, asked, now, ct);
        return Result<T>.Failure(new RuleViolation(
            RuleIds.Book1,
            ViolationKind.Conflict,
            $"{resource.Name} is booked {OfficeTime.DescribeSlot(held.Start, held.End)} (including a {held.BufferMinutes} min buffer). "
            + "Pick another time or another room.",
            new Dictionary<string, object?>
            {
                ["conflict"] = new ConflictSlot(held.Start, held.End),
                ["alternatives"] = alternatives,
            }));
    }

    private async Task<IReadOnlyList<Alternative>> AlternativesAsync(Resource resource, Booking asked, DateTimeOffset now, CancellationToken ct)
    {
        var candidates = await resources.ListActiveOfTypeAsync(resource.TypeCode, ct);
        var day = OfficeTime.DateOf(asked.Start);
        var dayEnd = OfficeTime.StartOfDay(day.AddDays(1));
        var around = await bookings.ListActiveOverlappingAsync(
            [.. candidates.Select(candidate => candidate.Id).Append(resource.Id).Distinct()],
            OfficeTime.StartOfDay(day),
            asked.OccupiedUntil > dayEnd ? asked.OccupiedUntil : dayEnd,
            ct);
        return BookingAlternatives.Find(
            resource, asked.Start, asked.End, asked.Attendees, NoFeatures, candidates, [.. around.Select(view => view.Booking)], asked.Id, now);
    }
}
