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
        DateTimeOffset? cancelledAt) => throw new NotImplementedException();

    public Guid Id => throw new NotImplementedException();

    public Guid BookingId => throw new NotImplementedException();

    public Guid CateringItemId => throw new NotImplementedException();

    public int Headcount => throw new NotImplementedException();

    public string? Notes => throw new NotImplementedException();

    public CateringOrderStatus Status => throw new NotImplementedException();

    public DateTimeOffset CreatedAt => throw new NotImplementedException();

    public DateTimeOffset? CancelledAt => throw new NotImplementedException();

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
        DateTimeOffset now) => throw new NotImplementedException();

    /// <summary>BOOK-5: the order re-checked as if new against the changed booking (its start, the room) at <paramref name="now"/>.</summary>
    public Result<CateringOrder> Change(
        Resource room,
        DateTimeOffset bookingStart,
        CateringItem item,
        int headcount,
        string? notes,
        ConstraintSet cateringRules,
        DateTimeOffset now) => throw new NotImplementedException();

    /// <summary>RES-4: cancelled with its room booking, at <paramref name="now"/>; it stays in history.</summary>
    public CateringOrder Cancel(DateTimeOffset now) => throw new NotImplementedException();

    public static CateringOrder Restore(
        Guid id,
        Guid bookingId,
        Guid cateringItemId,
        int headcount,
        string? notes,
        CateringOrderStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset? cancelledAt) => throw new NotImplementedException();
}
