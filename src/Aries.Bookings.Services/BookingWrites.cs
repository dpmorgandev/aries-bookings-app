using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>One create or change: who asks, for whom, on what, and the clock reading every rule is checked at.</summary>
internal sealed record Writing(
    Actor Actor,
    User Maker,
    User ForUser,
    Resource Resource,
    BookingView? Current,
    CateringItem? Item,
    BookingDetails Details,
    DateTimeOffset Now);

/// <summary>
/// What the booking writes share once their own checks are done: who the booking is for (BOOK-10), the commit tail
/// (BOOK-3, BOOK-1, the one save) and an admin's decision (CON-9).
/// </summary>
internal sealed class BookingWrites(
    IBookingRepository bookings,
    IUserRepository users,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    BookingCatering catering,
    BookingConflicts conflicts)
{
    public BookingCatering Catering => catering;

    public BookingConflicts Conflicts => conflicts;

    public static UserSummary Summary(User user) => new(user.Id, user.Name);

    public static Result<T> UnknownBooking<T>(Guid id) => Result<T>.Failure(new RuleViolation(
        RuleIds.Book4,
        ViolationKind.NotFound,
        $"No booking {id} exists. Check the id, or pick the booking from your bookings list."));

    public static bool MayAct(Actor actor, Booking booking) => actor.Role == Role.Admin || booking.ForUserId == actor.UserId;

    public static RuleViolation NotYours(string message) => new(RuleIds.Book4, ViolationKind.Forbidden, message);

    public static RuleViolation NotYoursToAct(string verb) => NotYours(
        $"This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.");

    /// <summary>A booking for its owner or an admin; <paramref name="verb"/> completes BOOK-4's refusal (api-contract C2.8's <c>{verb}</c>).</summary>
    public async Task<Result<BookingView>> ReadAsync(Actor actor, Guid id, string verb, CancellationToken ct)
    {
        var view = await bookings.GetByIdAsync(id, ct);
        if (view is null)
        {
            return UnknownBooking<BookingView>(id);
        }

        return MayAct(actor, view.Booking) ? Result<BookingView>.Success(view) : Result<BookingView>.Failure(NotYoursToAct(verb));
    }

    /// <summary>
    /// BOOK-10: who the booking is for. An Admin may name another user (404 when there is none); anyone else naming
    /// someone other than themselves is <c>Forbidden</c>.
    /// </summary>
    public async Task<Result<User>> ForUserAsync(Actor actor, User maker, Guid? forUserId, CancellationToken ct)
    {
        if (forUserId is not { } id || id == maker.Id)
        {
            return Result<User>.Success(maker);
        }

        if (actor.Role != Role.Admin)
        {
            return Result<User>.Failure(new RuleViolation(
                RuleIds.Book10,
                ViolationKind.Forbidden,
                "Only an admin can book for someone else. Remove forUserId, or sign in as an Admin."));
        }

        return await users.GetByIdAsync(id, ct) is { } forUser
            ? Result<User>.Success(forUser)
            : Result<User>.Failure(new RuleViolation(
                RuleIds.Book10,
                ViolationKind.NotFound,
                $"No user {id} exists. Check the id, or pick the user from the users list."));
    }

    /// <summary>
    /// The tail both writes share: every 422 rule together (BOOK-3), only then BOOK-1's overlap, then the one save
    /// staging the booking, the order and their audit entries; a save the database's exclusion refuses is BOOK-1 too.
    /// </summary>
    public async Task<Result<BookingView>> CommitAsync(
        Writing writing, Result<Booking> booking, CateringPlan plan, AskedSlot asked, CancellationToken ct)
    {
        if (await RefusalAsync(writing, booking, plan, asked, ct) is { } refusal)
        {
            return refusal;
        }

        var onBehalfOf = StageBooking(writing, booking.Value);
        catering.Stage(writing.Actor, plan, writing.Resource.Id, null, onBehalfOf, writing.Now);
        return await TrySaveAsync(ct)
            ? Result<BookingView>.Success(ViewOf(writing, booking.Value, plan))
            : await conflicts.OverlapAsync<BookingView>(asked, booking.Value, null, writing.Now, ct);
    }

    /// <summary>
    /// The same checks as <see cref="CommitAsync"/> (assistant C2, AGENT-3): the same violations word for word, and on
    /// success the booking as it would be. Nothing is staged, saved or audited.
    /// </summary>
    public async Task<Result<BookingView>> PreviewAsync(
        Writing writing, Result<Booking> booking, CateringPlan plan, AskedSlot asked, CancellationToken ct) =>
        await RefusalAsync(writing, booking, plan, asked, ct) ?? Result<BookingView>.Success(ViewOf(writing, booking.Value, plan));

    /// <summary>Every 422 rule together (BOOK-3), then BOOK-1's overlap; null when the write may go ahead.</summary>
    private async Task<Result<BookingView>?> RefusalAsync(
        Writing writing, Result<Booking> booking, CateringPlan plan, AskedSlot asked, CancellationToken ct)
    {
        if (!booking.IsSuccess || plan.Violations.Count > 0)
        {
            return await conflicts.RefusedAsync<BookingView>([.. booking.Violations, .. plan.Violations], asked, writing.Now, ct);
        }

        return await conflicts.FindClashAsync(booking.Value, ct) is { } clash
            ? await conflicts.OverlapAsync<BookingView>(asked, booking.Value, clash, writing.Now, ct)
            : null;
    }

    /// <summary>CON-9: an admin decides a pending booking; a rejection frees its slot, so its catering is cancelled with it (RES-4).</summary>
    public async Task<Result<BookingView>> DecideAsync(
        Actor actor, Guid id, string verb, Func<Booking, DateTimeOffset, Result<Booking>> decide, string? reason, CancellationToken ct)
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

        var decided = decide(current.Booking, now);
        if (!decided.IsSuccess)
        {
            return Result<BookingView>.Failure([.. decided.Violations]);
        }

        var because = string.IsNullOrWhiteSpace(reason) ? null : reason;
        bookings.Update(decided.Value);
        auditLog.Add(AuditEntries.For(
            actor, now, BookingAudit.Target(verb, decided.Value), BookingAudit.Changed(current.Booking, decided.Value), because));
        var cateringView = decided.Value.IsActive
            ? null
            : await catering.CancelWithBookingAsync(actor, id, current.Booking.ResourceId, because, now, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result<BookingView>.Success(current with { Booking = decided.Value, Catering = cateringView ?? current.Catering });
    }

    /// <summary>The one save; false when the database's exclusion constraint refused it (23P01, BOOK-1's backstop).</summary>
    public async Task<bool> TrySaveAsync(CancellationToken ct)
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

    /// <summary>Stages the booking's insert (a create) or change, with its entry; returns BOOK-10's on-behalf-of user for the entries that follow.</summary>
    private Guid? StageBooking(Writing writing, Booking booking)
    {
        if (writing.Current is { } current)
        {
            bookings.Update(booking);
            auditLog.Add(AuditEntries.For(
                writing.Actor, writing.Now, BookingAudit.Target("changed", booking), BookingAudit.Changed(current.Booking, booking)));
            return null;
        }

        var onBehalfOf = writing.ForUser.Id == writing.Actor.UserId ? (Guid?)null : writing.ForUser.Id;
        bookings.Add(booking);
        auditLog.Add(AuditEntries.For(
            writing.Actor, writing.Now, BookingAudit.Target("created", booking), BookingAudit.Created(booking), null, onBehalfOf));
        return onBehalfOf;
    }

    private static BookingView ViewOf(Writing writing, Booking booking, CateringPlan plan) =>
        writing.Current is { } current
            ? current with { Booking = booking, Catering = plan.View ?? current.Catering }
            : new BookingView(booking, writing.Resource, Summary(writing.ForUser), Summary(writing.Maker), null, plan.View);
}
