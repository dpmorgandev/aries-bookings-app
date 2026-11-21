using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Domain.Bookings;

/// <summary>A catering order's own status (data-model C2): cancelled with its room booking (RES-4).</summary>
public enum CateringOrderStatus
{
    Active,
    Cancelled,
}

/// <summary>
/// RES-4 (ruled D2): catering is an add-on to a room booking (headcount, menu item, notes), not a time-exclusive
/// resource; a child of its <see cref="Booking"/> (data-model C2, C6 <c>catering_orders</c>).
/// </summary>
public sealed class CateringOrder
{
    private CateringOrder(
        Guid id,
        Guid bookingId,
        Guid cateringItemId,
        int headcount,
        string? notes,
        CateringOrderStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset? cancelledAt)
    {
        Id = id;
        BookingId = bookingId;
        CateringItemId = cateringItemId;
        Headcount = headcount;
        Notes = notes;
        Status = status;
        CreatedAt = createdAt;
        CancelledAt = cancelledAt;
    }

    public Guid Id { get; }

    public Guid BookingId { get; }

    public Guid CateringItemId { get; }

    public int Headcount { get; }

    public string? Notes { get; }

    public CateringOrderStatus Status { get; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? CancelledAt { get; }

    /// <summary>
    /// RES-4, every way the order is wrong collected together (architecture C4): CON-2, the room booking's
    /// <paramref name="bookingStart"/> less <paramref name="now"/> is at least the Catering type's notice
    /// (<paramref name="cateringRules"/>); CON-5, the headcount is at most the room's seats; RES-4, the item is not
    /// retired and the resource is a room (catering is an add-on to a room booking).
    /// </summary>
    public static Result<CateringOrder> Create(
        Guid id,
        Guid bookingId,
        Resource room,
        DateTimeOffset bookingStart,
        CateringItem item,
        int headcount,
        string? notes,
        ConstraintSet cateringRules,
        DateTimeOffset now)
    {
        var violations = Violations(room, bookingStart, item, headcount, cateringRules, now);
        return violations.Length > 0
            ? Result<CateringOrder>.Failure(violations)
            : Result<CateringOrder>.Success(new CateringOrder(id, bookingId, item.Id, headcount, notes, CateringOrderStatus.Active, now, cancelledAt: null));
    }

    /// <summary>BOOK-5: the order re-checked as if new against the changed booking (its start, the room) at <paramref name="now"/>.</summary>
    public Result<CateringOrder> Change(
        Resource room,
        DateTimeOffset bookingStart,
        CateringItem item,
        int headcount,
        string? notes,
        ConstraintSet cateringRules,
        DateTimeOffset now)
    {
        var violations = Violations(room, bookingStart, item, headcount, cateringRules, now);
        return violations.Length > 0
            ? Result<CateringOrder>.Failure(violations)
            : Result<CateringOrder>.Success(new CateringOrder(Id, BookingId, item.Id, headcount, notes, Status, CreatedAt, CancelledAt));
    }

    /// <summary>RES-4: cancelled with its room booking, at <paramref name="now"/>; it stays in history.</summary>
    public CateringOrder Cancel(DateTimeOffset now) =>
        new(Id, BookingId, CateringItemId, Headcount, Notes, CateringOrderStatus.Cancelled, CreatedAt, now);

    public static CateringOrder Restore(
        Guid id,
        Guid bookingId,
        Guid cateringItemId,
        int headcount,
        string? notes,
        CateringOrderStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset? cancelledAt) =>
        new(id, bookingId, cateringItemId, headcount, notes, status, createdAt, cancelledAt);

    private static RuleViolation[] Violations(
        Resource room,
        DateTimeOffset bookingStart,
        CateringItem item,
        int headcount,
        ConstraintSet cateringRules,
        DateTimeOffset now)
    {
        RuleViolation?[] violations =
        [
            item.IsRetired ? Res4($"{item.Name} is no longer on the menu. Pick another item.") : null,
            room.TypeCode != ResourceTypeCodes.Room ? Res4($"Catering goes with a room booking, not a {room.TypeCode}. Remove the catering.") : null,
            headcount < 1 ? Res4($"Catering needs at least 1 person; {headcount} was given. Give the headcount as a whole number of 1 or more.") : null,
            cateringRules.Find<MinNotice>() is { } notice ? ConstraintChecks.CateringTooLittleNotice(notice, bookingStart, now) : null,
            ConstraintChecks.TooManyPeople(room, headcount),
        ];
        return [.. violations.OfType<RuleViolation>()];
    }

    private static RuleViolation Res4(string message) => new(RuleIds.Res4, ViolationKind.BusinessRule, message);
}
