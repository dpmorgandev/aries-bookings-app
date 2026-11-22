using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Bookings;

/// <summary>
/// A booking or a block (data-model C2, C4, C7): the aggregate root. Half-open <c>[Start, End)</c>; the slot it holds
/// against other rows is <c>[Start, OccupiedUntil)</c>, where <c>OccupiedUntil = End + BufferMinutes</c> (CON-7).
/// </summary>
public sealed class Booking
{
    private Booking(
        Guid id,
        BookingKind kind,
        Guid resourceId,
        DateTimeOffset start,
        DateTimeOffset end,
        int bufferMinutes,
        DateTimeOffset occupiedUntil,
        BookingStatus status,
        Guid? forUserId,
        Guid madeByUserId,
        int? attendees,
        int? seatsAtBooking,
        string? title,
        string? reason,
        DateTimeOffset createdAt,
        DateTimeOffset? cancelledAt,
        Guid? cancelledByUserId,
        string? cancellationReason,
        DateTimeOffset? decidedAt,
        Guid? decidedByUserId,
        DateTimeOffset? checkedInAt)
    {
        Id = id;
        Kind = kind;
        ResourceId = resourceId;
        Start = start;
        End = end;
        BufferMinutes = bufferMinutes;
        OccupiedUntil = occupiedUntil;
        Status = status;
        ForUserId = forUserId;
        MadeByUserId = madeByUserId;
        Attendees = attendees;
        SeatsAtBooking = seatsAtBooking;
        Title = title;
        Reason = reason;
        CreatedAt = createdAt;
        CancelledAt = cancelledAt;
        CancelledByUserId = cancelledByUserId;
        CancellationReason = cancellationReason;
        DecidedAt = decidedAt;
        DecidedByUserId = decidedByUserId;
        CheckedInAt = checkedInAt;
    }

    public Guid Id { get; }

    public BookingKind Kind { get; }

    public Guid ResourceId { get; }

    public DateTimeOffset Start { get; }

    public DateTimeOffset End { get; }

    public int BufferMinutes { get; }

    public DateTimeOffset OccupiedUntil { get; }

    public BookingStatus Status { get; }

    /// <summary>Who it is for (BOOK-6 lists by it); null for a block.</summary>
    public Guid? ForUserId { get; }

    /// <summary>Who made it: equal to <see cref="ForUserId"/> unless an admin booked on someone's behalf (BOOK-10).</summary>
    public Guid MadeByUserId { get; }

    public int? Attendees { get; }

    /// <summary>The resource's seats when booked, so a later seat change doesn't rewrite UTIL-4 history.</summary>
    public int? SeatsAtBooking { get; }

    public string? Title { get; }

    /// <summary>A block's reason (RES-5); null for a booking.</summary>
    public string? Reason { get; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? CancelledAt { get; }

    public Guid? CancelledByUserId { get; }

    public string? CancellationReason { get; }

    public DateTimeOffset? DecidedAt { get; }

    public Guid? DecidedByUserId { get; }

    public DateTimeOffset? CheckedInAt { get; }

    /// <summary>BOOK-7: the instant the auto-release freed the slot, kept in the cancellation instant; null unless <c>Released</c>.</summary>
    public DateTimeOffset? ReleasedAt => Status == BookingStatus.Released ? CancelledAt : null;

    /// <summary><see cref="BookingStatus.Pending"/> or <see cref="BookingStatus.Confirmed"/>: the row holds its slot.</summary>
    public bool IsActive => Status is BookingStatus.Pending or BookingStatus.Confirmed;

    /// <summary>
    /// A new confirmed booking, created at <paramref name="now"/>. Every 422 rule is collected together (architecture
    /// C4): BOOK-2 (end after start, both on the 15-minute grid in Europe/London, start not before <paramref name="now"/>)
    /// and RES-2 (the resource is retired). The overlap (BOOK-1) is <see cref="FindClash"/>'s, checked after these pass.
    /// </summary>
    public static Result<Booking> Create(
        Guid id,
        Resource resource,
        Guid forUserId,
        Guid madeByUserId,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        string? title,
        int bufferMinutes,
        DateTimeOffset now)
    {
        var violations = RuleViolations(resource, start, end, now);
        return violations.Length > 0
            ? Result<Booking>.Failure(violations)
            : Result<Booking>.Success(Opened(id, resource, forUserId, madeByUserId, start, end, attendees, title, bufferMinutes, BookingStatus.Confirmed, now));
    }

    /// <summary>
    /// A new booking for <paramref name="forUser"/> (BOOK-10: made by <paramref name="madeByUserId"/>), created at
    /// <paramref name="now"/> under the resource's effective <paramref name="rules"/>. Every 422 rule is collected
    /// together (architecture C4, BOOK-3): BOOK-2, RES-2 and CON-1..8 (<see cref="ConstraintSet.Check"/>, with
    /// <paramref name="forUserBookingsOfType"/> for CON-8). On success it holds its slot to
    /// <c>End + rules.BufferMinutes</c> (CON-7) and starts <c>Pending</c> when the rules need approval (CON-9), else
    /// <c>Confirmed</c>.
    /// </summary>
    public static Result<Booking> Create(
        Guid id,
        Resource resource,
        User forUser,
        Guid madeByUserId,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        string? title,
        ConstraintSet rules,
        IReadOnlyList<Booking> forUserBookingsOfType,
        DateTimeOffset now)
    {
        var violations = ViolationsUnder(id, resource, forUser, start, end, attendees, rules, forUserBookingsOfType, now);
        if (violations.Length > 0)
        {
            return Result<Booking>.Failure(violations);
        }

        var status = rules.NeedsApproval ? BookingStatus.Pending : BookingStatus.Confirmed;
        return Result<Booking>.Success(
            Opened(id, resource, forUser.Id, madeByUserId, start, end, attendees, title, rules.BufferMinutes, status, now));
    }

    /// <summary>RES-5: a confirmed block with its reason, buffer 0, for nobody; BOOK-2's interval and grid checked as for a booking.</summary>
    public static Result<Booking> CreateBlock(
        Guid id,
        Resource resource,
        Guid madeByUserId,
        DateTimeOffset start,
        DateTimeOffset end,
        string reason,
        DateTimeOffset now)
    {
        var violations = BlockViolations(resource, start, end, now);
        if (violations.Length > 0)
        {
            return Result<Booking>.Failure(violations);
        }

        var utcEnd = end.ToUniversalTime();
        return Result<Booking>.Success(new Booking(
            id,
            BookingKind.Block,
            resource.Id,
            start.ToUniversalTime(),
            utcEnd,
            bufferMinutes: 0,
            utcEnd,
            BookingStatus.Confirmed,
            forUserId: null,
            madeByUserId,
            attendees: null,
            seatsAtBooking: null,
            title: null,
            reason,
            now,
            cancelledAt: null,
            cancelledByUserId: null,
            cancellationReason: null,
            decidedAt: null,
            decidedByUserId: null,
            checkedInAt: null));
    }

    /// <summary>
    /// BOOK-5: rescheduled, or its attendees and title changed, with every rule re-checked as if new. A booking that
    /// no longer holds its slot can't be changed (a <c>Conflict</c>, like cancelling twice). A block is never changed
    /// (RES-5, api-contract C8.3): it is lifted by cancelling it, whatever its status.
    /// </summary>
    public Result<Booking> Change(
        Resource resource,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        string? title,
        int bufferMinutes,
        DateTimeOffset now)
    {
        if (UnchangeableBecause(resource) is { } refusal)
        {
            return Result<Booking>.Failure(refusal);
        }

        var violations = RuleViolations(resource, start, end, now);
        return violations.Length > 0
            ? Result<Booking>.Failure(violations)
            : Result<Booking>.Success(Rescheduled(start, end, attendees, title, bufferMinutes));
    }

    /// <summary>
    /// BOOK-5 under the effective <paramref name="rules"/>: every rule re-checked as if new (BOOK-2, RES-2, CON-1..8),
    /// this booking never counting against itself (CON-8); the slot is held to <c>End + rules.BufferMinutes</c> (CON-7).
    /// A block or a booking that no longer holds its slot is refused as by the other <c>Change</c>.
    /// </summary>
    public Result<Booking> Change(
        Resource resource,
        User forUser,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        string? title,
        ConstraintSet rules,
        IReadOnlyList<Booking> forUserBookingsOfType,
        DateTimeOffset now)
    {
        if (UnchangeableBecause(resource) is { } refusal)
        {
            return Result<Booking>.Failure(refusal);
        }

        var violations = ViolationsUnder(Id, resource, forUser, start, end, attendees, rules, forUserBookingsOfType, now);
        return violations.Length > 0
            ? Result<Booking>.Failure(violations)
            : Result<Booking>.Success(Rescheduled(start, end, attendees, title, rules.BufferMinutes));
    }

    /// <summary>
    /// CON-9: an admin approves a <c>Pending</c> booking, so it becomes <c>Confirmed</c> with <c>DecidedAt</c> and
    /// <c>DecidedByUserId</c> set. Any other status is a 409 CON-9 conflict.
    /// </summary>
    public Result<Booking> Approve(Guid adminId, DateTimeOffset now) => Decided(BookingStatus.Confirmed, adminId, now);

    /// <summary>
    /// CON-9: an admin rejects a <c>Pending</c> booking, so it becomes <c>Rejected</c> and frees its slot, with
    /// <c>DecidedAt</c> and <c>DecidedByUserId</c> set. Any other status is a 409 CON-9 conflict.
    /// </summary>
    public Result<Booking> Reject(Guid adminId, DateTimeOffset now) => Decided(BookingStatus.Rejected, adminId, now);

    /// <summary>
    /// BOOK-4, in api-contract C4's order: someone else's booking cancelled by a Member is <c>Forbidden</c>; an
    /// inactive one is a <c>Conflict</c> (cancelling twice); an admin cancelling someone else's without a reason is a
    /// business-rule violation. The cancelled row frees its slot and stays in history.
    /// </summary>
    public Result<Booking> Cancel(Guid byUserId, Role byRole, string? reason, DateTimeOffset now)
    {
        var isOwn = ForUserId == byUserId;
        if (!isOwn && byRole != Role.Admin)
        {
            return Refused(ViolationKind.Forbidden, "This booking belongs to someone else, so only its booker or an admin can cancel it. Sign in as the booker, or as an Admin.");
        }

        if (!IsActive)
        {
            return Refused(ViolationKind.Conflict, "This booking was already cancelled, so nothing changed.");
        }

        if (!isOwn && string.IsNullOrWhiteSpace(reason))
        {
            return Refused(ViolationKind.BusinessRule, "A reason is needed to cancel someone else's booking. Add the reason and try again.");
        }

        return Result<Booking>.Success(With(draft =>
        {
            draft.Status = BookingStatus.Cancelled;
            draft.CancelledAt = now;
            draft.CancelledByUserId = byUserId;
            draft.CancellationReason = string.IsNullOrWhiteSpace(reason) ? null : reason;
        }));
    }

    /// <summary>
    /// BOOK-7 (api-contract C8.6.1): checked in at <paramref name="now"/>, open from 15 minutes before the start to 15
    /// minutes after it, both inclusive. A second check-in is a <c>Conflict</c>; too early, too late, a block, a booking
    /// on a resource that is not a room, or one that is not <c>Confirmed</c> is a business-rule violation.
    /// </summary>
    public Result<Booking> CheckIn(Resource resource, DateTimeOffset now)
    {
        if (CheckedInAt is { } first)
        {
            return CheckInRefused(
                ViolationKind.Conflict,
                $"You checked in to {resource.Name} at {OfficeTime.DescribeTime(first)}, so nothing changed.",
                "Already checked in");
        }

        if (Kind == BookingKind.Block || Status != BookingStatus.Confirmed)
        {
            var status = Kind == BookingKind.Block ? "a block" : Status.ToString().ToLowerInvariant();
            return CheckInRefused(ViolationKind.BusinessRule, $"This booking is {status}, so it can't be checked in. Only a confirmed booking can.");
        }

        if (resource.TypeCode != ResourceTypeCodes.Room)
        {
            return CheckInRefused(ViolationKind.BusinessRule, $"{resource.Name} is a car, and only room bookings are checked in. Nothing to do.");
        }

        if (now < Start - CheckInWindow)
        {
            return CheckInRefused(
                ViolationKind.BusinessRule,
                $"Check-in for {resource.Name} opens at {OfficeTime.DescribeTime(Start - CheckInWindow)}, 15 min before the start. Check in from then.",
                "Check-in not open yet");
        }

        if (now > Start + CheckInWindow)
        {
            return CheckInRefused(
                ViolationKind.BusinessRule,
                $"Check-in for {resource.Name} closed at {OfficeTime.DescribeTime(Start + CheckInWindow)}, 15 min after the start. Book it again if you still need it.",
                "Check-in closed");
        }

        return Result<Booking>.Success(With(draft => draft.CheckedInAt = now));
    }

    /// <summary>
    /// BOOK-7's auto-release (api-contract C8.6.1.3): a <c>Confirmed</c> room booking not checked in that is still running,
    /// start + 15 minutes &lt; <paramref name="now"/> &lt; end (strict on both sides), becomes <c>Released</c> and frees its
    /// slot. Anything else is refused: at exactly start + 15 minutes it is not yet due, and an ended booking is history.
    /// </summary>
    public Result<Booking> Release(Resource resource, DateTimeOffset now) =>
        IsDueForRelease(resource, now)
            ? Result<Booking>.Success(With(draft =>
            {
                draft.Status = BookingStatus.Released;
                draft.CancelledAt = now;
            }))
            : Result<Booking>.Failure(new RuleViolation(
                RuleIds.Book7,
                ViolationKind.BusinessRule,
                $"This booking on {resource.Name} is not due for release: only a confirmed room booking not checked in that is still running more than 15 minutes after its start is."));

    /// <summary>
    /// BOOK-1 (domain half): the first active row on the same resource, other than this booking itself (BOOK-5), whose
    /// <c>[Start, OccupiedUntil)</c> overlaps this one's; null when the slot is free. Touching intervals don't clash.
    /// </summary>
    public Booking? FindClash(IEnumerable<Booking> others) => others
        .Where(other => other.Id != Id && other.IsActive && other.ResourceId == ResourceId)
        .Where(other => Start < other.OccupiedUntil && other.Start < OccupiedUntil)
        .OrderBy(other => other.Start)
        .FirstOrDefault();

    public static Booking Restore(
        Guid id,
        BookingKind kind,
        Guid resourceId,
        DateTimeOffset start,
        DateTimeOffset end,
        int bufferMinutes,
        DateTimeOffset occupiedUntil,
        BookingStatus status,
        Guid? forUserId,
        Guid madeByUserId,
        int? attendees,
        int? seatsAtBooking,
        string? title,
        string? reason,
        DateTimeOffset createdAt,
        DateTimeOffset? cancelledAt,
        Guid? cancelledByUserId,
        string? cancellationReason,
        DateTimeOffset? decidedAt,
        Guid? decidedByUserId,
        DateTimeOffset? checkedInAt) =>
        new(
            id,
            kind,
            resourceId,
            start,
            end,
            bufferMinutes,
            occupiedUntil,
            status,
            forUserId,
            madeByUserId,
            attendees,
            seatsAtBooking,
            title,
            reason,
            createdAt,
            cancelledAt,
            cancelledByUserId,
            cancellationReason,
            decidedAt,
            decidedByUserId,
            checkedInAt);

    private static readonly TimeSpan CheckInWindow = TimeSpan.FromMinutes(15);

    private bool IsDueForRelease(Resource resource, DateTimeOffset now) =>
        Kind == BookingKind.Booking
        && Status == BookingStatus.Confirmed
        && resource.TypeCode == ResourceTypeCodes.Room
        && CheckedInAt is null
        && Start + CheckInWindow < now
        && now < End;

    private static Result<Booking> CheckInRefused(ViolationKind kind, string message, string? title = null) =>
        Result<Booking>.Failure(new RuleViolation(RuleIds.Book7, kind, message, Title: title));

    /// <summary>A copy of this booking with <paramref name="change"/> applied; the one place a changed booking is built.</summary>
    private Booking With(Action<Draft> change)
    {
        var draft = new Draft(this);
        change(draft);
        return new Booking(
            Id,
            Kind,
            ResourceId,
            draft.Start,
            draft.End,
            draft.BufferMinutes,
            draft.OccupiedUntil,
            draft.Status,
            ForUserId,
            MadeByUserId,
            draft.Attendees,
            SeatsAtBooking,
            draft.Title,
            Reason,
            CreatedAt,
            draft.CancelledAt,
            draft.CancelledByUserId,
            draft.CancellationReason,
            draft.DecidedAt,
            draft.DecidedByUserId,
            draft.CheckedInAt);
    }

    /// <summary>The fields a change may alter, starting as this booking's own.</summary>
    private sealed class Draft(Booking from)
    {
        public DateTimeOffset Start { get; set; } = from.Start;

        public DateTimeOffset End { get; set; } = from.End;

        public int BufferMinutes { get; set; } = from.BufferMinutes;

        public DateTimeOffset OccupiedUntil { get; set; } = from.OccupiedUntil;

        public BookingStatus Status { get; set; } = from.Status;

        public int? Attendees { get; set; } = from.Attendees;

        public string? Title { get; set; } = from.Title;

        public DateTimeOffset? CancelledAt { get; set; } = from.CancelledAt;

        public Guid? CancelledByUserId { get; set; } = from.CancelledByUserId;

        public string? CancellationReason { get; set; } = from.CancellationReason;

        public DateTimeOffset? DecidedAt { get; set; } = from.DecidedAt;

        public Guid? DecidedByUserId { get; set; } = from.DecidedByUserId;

        public DateTimeOffset? CheckedInAt { get; set; } = from.CheckedInAt;
    }

    private static Booking Opened(
        Guid id,
        Resource resource,
        Guid forUserId,
        Guid madeByUserId,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        string? title,
        int bufferMinutes,
        BookingStatus status,
        DateTimeOffset now)
    {
        var utcEnd = end.ToUniversalTime();
        return new Booking(
            id,
            BookingKind.Booking,
            resource.Id,
            start.ToUniversalTime(),
            utcEnd,
            bufferMinutes,
            utcEnd.AddMinutes(bufferMinutes),
            status,
            forUserId,
            madeByUserId,
            attendees,
            resource.Seats,
            title,
            reason: null,
            now,
            cancelledAt: null,
            cancelledByUserId: null,
            cancellationReason: null,
            decidedAt: null,
            decidedByUserId: null,
            checkedInAt: null);
    }

    /// <summary>BOOK-2, RES-2 and CON-1..8 together (architecture C4), the booking <paramref name="id"/> never counting against itself.</summary>
    private static RuleViolation[] ViolationsUnder(
        Guid id,
        Resource resource,
        User forUser,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        ConstraintSet rules,
        IReadOnlyList<Booking> forUserBookingsOfType,
        DateTimeOffset now) =>
        [.. RuleViolations(resource, start, end, now)
            .Concat(rules.Check(new BookingRequest(id, resource, forUser, start, end, attendees, forUserBookingsOfType, now)))];

    /// <summary>A block is never changed (RES-5) and a booking that no longer holds its slot can't be (BOOK-5); otherwise null.</summary>
    private RuleViolation? UnchangeableBecause(Resource resource)
    {
        if (Kind == BookingKind.Block)
        {
            return new RuleViolation(
                RuleIds.Res5,
                ViolationKind.Conflict,
                $"This is a block on {resource.Name}, so it can't be changed. Cancel the block to lift it, then add a new block for the new period.");
        }

        return IsActive
            ? null
            : new RuleViolation(
                RuleIds.Book5,
                ViolationKind.Conflict,
                $"This booking is {Status.ToString().ToLowerInvariant()}, so it can't be changed. Make a new booking instead.");
    }

    private Booking Rescheduled(DateTimeOffset start, DateTimeOffset end, int? attendees, string? title, int bufferMinutes) =>
        With(draft =>
        {
            draft.Start = start.ToUniversalTime();
            draft.End = end.ToUniversalTime();
            draft.BufferMinutes = bufferMinutes;
            draft.OccupiedUntil = draft.End.AddMinutes(bufferMinutes);
            draft.Attendees = attendees;
            draft.Title = title;
        });

    /// <summary>CON-9: only a pending booking is decided; anything else is a conflict naming its status as the wire shows it (api-contract C2.8).</summary>
    private Result<Booking> Decided(BookingStatus decision, Guid adminId, DateTimeOffset now)
    {
        if (Status != BookingStatus.Pending)
        {
            return Result<Booking>.Failure(new RuleViolation(
                RuleIds.Con9,
                ViolationKind.Conflict,
                $"This booking is {WireStatus(Status)}, so it can't be approved or rejected. Only a pending booking can."));
        }

        return Result<Booking>.Success(With(draft =>
        {
            draft.Status = decision;
            draft.DecidedAt = now;
            draft.DecidedByUserId = adminId;
        }));
    }

    /// <summary>The status as api-contract C9 writes it in lower case: <c>pending</c>, <c>active</c>, or <c>cancelled</c> for every row that gave up its slot.</summary>
    private static string WireStatus(BookingStatus status) => status switch
    {
        BookingStatus.Pending => "pending",
        BookingStatus.Confirmed => "active",
        _ => "cancelled",
    };

    private static Result<Booking> Refused(ViolationKind kind, string message) =>
        Result<Booking>.Failure(new RuleViolation(RuleIds.Book4, kind, message));

    private static RuleViolation[] RuleViolations(Resource resource, DateTimeOffset start, DateTimeOffset end, DateTimeOffset now) =>
        WithRetirement(resource, IntervalViolations("booking", start, end, now));

    private static RuleViolation[] BlockViolations(Resource resource, DateTimeOffset start, DateTimeOffset end, DateTimeOffset now) =>
        WithRetirement(resource, IntervalViolations("block", start, end, now));

    private static RuleViolation[] WithRetirement(Resource resource, RuleViolation[] violations) =>
        resource.IsRetired
            ? [.. violations, new RuleViolation(
                RuleIds.Res2,
                ViolationKind.BusinessRule,
                $"{resource.Name} is retired, so it can't be booked. Pick a resource that is still active.")]
            : violations;

    /// <summary>BOOK-2: every way the interval is wrong, together (architecture C4).</summary>
    private static RuleViolation[] IntervalViolations(string kind, DateTimeOffset start, DateTimeOffset end, DateTimeOffset now)
    {
        var violations = new List<RuleViolation>();
        if (end <= start)
        {
            violations.Add(Book2(
                $"The {kind} ends at {OfficeTime.Describe(end)}, which is not after its start at {OfficeTime.Describe(start)}. Choose an end after the start."));
        }

        if (!OfficeTime.IsOnGrid(start))
        {
            violations.Add(Book2($"The start {OfficeTime.Describe(start)} is not on the 15-minute grid. Choose a start at :00, :15, :30 or :45."));
        }

        if (!OfficeTime.IsOnGrid(end))
        {
            violations.Add(Book2($"The end {OfficeTime.Describe(end)} is not on the 15-minute grid. Choose an end at :00, :15, :30 or :45."));
        }

        if (start < now)
        {
            violations.Add(Book2($"The start {OfficeTime.Describe(start)} has already passed. Choose a start from now on."));
        }

        return [.. violations];
    }

    private static RuleViolation Book2(string message) => new(RuleIds.Book2, ViolationKind.BusinessRule, message);
}
