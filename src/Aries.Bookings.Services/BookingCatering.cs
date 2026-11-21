using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>
/// What a booking's <c>catering</c> asks for, worked out but not yet written: the order before and after, the menu item
/// behind it, and every way it breaks RES-4, CON-2 or CON-5.
/// </summary>
internal sealed record CateringPlan(CateringOrder? Before, CateringOrder? After, CateringItem? Item, IReadOnlyList<RuleViolation> Violations)
{
    public static CateringPlan None { get; } = new(null, null, null, []);

    /// <summary>The order as the booking shows it (api-contract C9 amendment AC), or null when the booking has none.</summary>
    public CateringView? View => After is null ? null : new CateringView(After, Item!.Name);
}

/// <summary>
/// RES-4's catering as an add-on to a room booking: ordered with the booking, re-checked when it changes, and
/// cancelled with it, every write staged in the booking use case's one save with its audit entry.
/// </summary>
internal sealed class BookingCatering(
    ICateringItemRepository items, ICateringOrderRepository orders, IConstraintRepository constraints, IAuditLog auditLog)
{
    /// <summary>The menu item asked for, or null when none was asked for or it is not on the menu at all (the caller says which).</summary>
    public async Task<CateringItem?> FindItemAsync(CateringDetails? asked, CancellationToken ct) =>
        asked is null ? null : await items.GetByIdAsync(asked.ItemId, ct);

    public Task<CateringOrder?> ActiveOrderAsync(Guid bookingId, CancellationToken ct) => orders.GetActiveForBookingAsync(bookingId, ct);

    /// <summary>
    /// The order a booking should end with: a new one when none exists, the existing one re-checked as if new (BOOK-5), or
    /// the existing one cancelled when the booking now asks for none.
    /// </summary>
    public async Task<CateringPlan> PlanAsync(
        CateringOrder? existing,
        Guid bookingId,
        Resource room,
        DateTimeOffset bookingStart,
        CateringDetails? asked,
        CateringItem? item,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (asked is null || item is null)
        {
            return existing is null ? CateringPlan.None : await CancelPlanAsync(existing, now, ct);
        }

        var rules = await constraints.GetForTypeAsync(ResourceTypeCodes.Catering, ct);
        var result = existing is null
            ? CateringOrder.Create(Guid.CreateVersion7(now), bookingId, room, bookingStart, item, asked.Headcount, asked.Notes, rules, now)
            : existing.Change(room, bookingStart, item, asked.Headcount, asked.Notes, rules, now);
        return result.IsSuccess
            ? new CateringPlan(existing, result.Value, item, [])
            : new CateringPlan(existing, null, item, result.Violations);
    }

    /// <summary>Cancels the booking's active order with it (data-model C7), staged; null when it has none.</summary>
    public async Task<CateringView?> CancelWithBookingAsync(
        Actor actor, Guid bookingId, Guid resourceId, string? reason, DateTimeOffset now, CancellationToken ct)
    {
        if (await orders.GetActiveForBookingAsync(bookingId, ct) is not { } existing)
        {
            return null;
        }

        var plan = await CancelPlanAsync(existing, now, ct);
        Stage(actor, plan, resourceId, reason, null, now);
        return plan.View;
    }

    /// <summary>Stages the order's insert or change and its <c>catering.ordered</c> or <c>catering.cancelled</c> entry.</summary>
    public void Stage(Actor actor, CateringPlan plan, Guid resourceId, string? reason, Guid? onBehalfOfUserId, DateTimeOffset now)
    {
        if (plan.After is not { } after)
        {
            return;
        }

        var verb = after.Status == CateringOrderStatus.Cancelled ? "cancelled" : "ordered";
        var changes = plan.Before is { } before ? BookingAudit.CateringChanged(before, after) : BookingAudit.CateringOrdered(after);
        if (plan.Before is null)
        {
            orders.Add(after);
        }
        else
        {
            orders.Update(after);
        }

        auditLog.Add(AuditEntries.For(actor, now, BookingAudit.CateringTarget(verb, after, resourceId), changes, reason, onBehalfOfUserId));
    }

    private async Task<CateringPlan> CancelPlanAsync(CateringOrder existing, DateTimeOffset now, CancellationToken ct) =>
        new(existing, existing.Cancel(now), await items.GetByIdAsync(existing.CateringItemId, ct), []);
}
