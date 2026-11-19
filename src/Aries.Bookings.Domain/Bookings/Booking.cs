using Aries.Bookings.Domain.Common;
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
        DateTimeOffset? checkedInAt) =>
        throw new NotImplementedException();

    public Guid Id => throw new NotImplementedException();

    public BookingKind Kind => throw new NotImplementedException();

    public Guid ResourceId => throw new NotImplementedException();

    public DateTimeOffset Start => throw new NotImplementedException();

    public DateTimeOffset End => throw new NotImplementedException();

    public int BufferMinutes => throw new NotImplementedException();

    public DateTimeOffset OccupiedUntil => throw new NotImplementedException();

    public BookingStatus Status => throw new NotImplementedException();

    /// <summary>Who it is for (BOOK-6 lists by it); null for a block.</summary>
    public Guid? ForUserId => throw new NotImplementedException();

    /// <summary>Who made it: equal to <see cref="ForUserId"/> unless an admin booked on someone's behalf (BOOK-10).</summary>
    public Guid MadeByUserId => throw new NotImplementedException();

    public int? Attendees => throw new NotImplementedException();

    /// <summary>The resource's seats when booked, so a later seat change doesn't rewrite UTIL-4 history.</summary>
    public int? SeatsAtBooking => throw new NotImplementedException();

    public string? Title => throw new NotImplementedException();

    /// <summary>A block's reason (RES-5); null for a booking.</summary>
    public string? Reason => throw new NotImplementedException();

    public DateTimeOffset CreatedAt => throw new NotImplementedException();

    public DateTimeOffset? CancelledAt => throw new NotImplementedException();

    public Guid? CancelledByUserId => throw new NotImplementedException();

    public string? CancellationReason => throw new NotImplementedException();

    public DateTimeOffset? DecidedAt => throw new NotImplementedException();

    public Guid? DecidedByUserId => throw new NotImplementedException();

    public DateTimeOffset? CheckedInAt => throw new NotImplementedException();

    /// <summary><see cref="BookingStatus.Pending"/> or <see cref="BookingStatus.Confirmed"/>: the row holds its slot.</summary>
    public bool IsActive => throw new NotImplementedException();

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
        DateTimeOffset now) =>
        throw new NotImplementedException();

    /// <summary>RES-5: a confirmed block with its reason, buffer 0, for nobody; BOOK-2's interval and grid checked as for a booking.</summary>
    public static Result<Booking> CreateBlock(
        Guid id,
        Resource resource,
        Guid madeByUserId,
        DateTimeOffset start,
        DateTimeOffset end,
        string reason,
        DateTimeOffset now) =>
        throw new NotImplementedException();

    /// <summary>BOOK-5: rescheduled, or its attendees and title changed, with every rule re-checked as if new.</summary>
    public Result<Booking> Change(
        Resource resource,
        DateTimeOffset start,
        DateTimeOffset end,
        int? attendees,
        string? title,
        int bufferMinutes,
        DateTimeOffset now) =>
        throw new NotImplementedException();

    /// <summary>
    /// BOOK-4, in api-contract C4's order: someone else's booking cancelled by a Member is <c>Forbidden</c>; an
    /// inactive one is a <c>Conflict</c> (cancelling twice); an admin cancelling someone else's without a reason is a
    /// business-rule violation. The cancelled row frees its slot and stays in history.
    /// </summary>
    public Result<Booking> Cancel(Guid byUserId, Role byRole, string? reason, DateTimeOffset now) =>
        throw new NotImplementedException();

    /// <summary>
    /// BOOK-1 (domain half): the first active row on the same resource, other than this booking itself (BOOK-5), whose
    /// <c>[Start, OccupiedUntil)</c> overlaps this one's; null when the slot is free. Touching intervals don't clash.
    /// </summary>
    public Booking? FindClash(IEnumerable<Booking> others) => throw new NotImplementedException();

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
        throw new NotImplementedException();
}
