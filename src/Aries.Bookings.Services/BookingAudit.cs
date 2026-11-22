using System.Globalization;
using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Bookings;

namespace Aries.Bookings.Services;

/// <summary>What AUDIT-1 records about a booking or a block (data-model C8): its action, and the fields before and after.</summary>
internal static class BookingAudit
{
    private static readonly IReadOnlyDictionary<string, string?> NoFields = new Dictionary<string, string?>();

    /// <summary><c>booking.&lt;verb&gt;</c>, or <c>block.&lt;verb&gt;</c> for a block (RES-5).</summary>
    public static AuditTarget Target(string verb, Booking booking) => booking.Kind == BookingKind.Block
        ? new AuditTarget($"block.{verb}", "Block", booking.Id, booking.ResourceId)
        : new AuditTarget($"booking.{verb}", "Booking", booking.Id, booking.ResourceId);

    /// <summary><c>catering.&lt;verb&gt;</c> (RES-4): the order's own entry, against the room it is for.</summary>
    public static AuditTarget CateringTarget(string verb, CateringOrder order, Guid resourceId) =>
        new($"catering.{verb}", "CateringOrder", order.Id, resourceId);

    public static IReadOnlyList<FieldChange> Created(Booking booking) => AuditEntries.Diff(NoFields, Fields(booking));

    public static IReadOnlyList<FieldChange> Changed(Booking before, Booking after) => AuditEntries.Diff(Fields(before), Fields(after));

    public static IReadOnlyList<FieldChange> CateringOrdered(CateringOrder order) => AuditEntries.Diff(NoFields, Fields(order));

    public static IReadOnlyList<FieldChange> CateringChanged(CateringOrder before, CateringOrder after) =>
        AuditEntries.Diff(Fields(before), Fields(after));

    private static Dictionary<string, string?> Fields(Booking booking) => new()
    {
        ["status"] = booking.Status.ToString(),
        ["start"] = AuditEntries.Text(booking.Start),
        ["end"] = AuditEntries.Text(booking.End),
        ["attendees"] = booking.Attendees?.ToString(CultureInfo.InvariantCulture),
        ["title"] = booking.Title,
        ["reason"] = booking.Reason,
        ["cancelledAt"] = booking.Status != BookingStatus.Released && booking.CancelledAt is { } at ? AuditEntries.Text(at) : null,
        ["cancelledBy"] = booking.CancelledByUserId?.ToString(),
        ["cancellationReason"] = booking.CancellationReason,
        ["decidedAt"] = booking.DecidedAt is { } decided ? AuditEntries.Text(decided) : null,
        ["decidedBy"] = booking.DecidedByUserId?.ToString(),
        ["checkedInAt"] = booking.CheckedInAt is { } checkedIn ? AuditEntries.Text(checkedIn) : null,
    };

    private static Dictionary<string, string?> Fields(CateringOrder order) => new()
    {
        ["item"] = order.CateringItemId.ToString(),
        ["headcount"] = order.Headcount.ToString(CultureInfo.InvariantCulture),
        ["notes"] = order.Notes,
        ["status"] = order.Status.ToString(),
        ["cancelledAt"] = order.CancelledAt is { } at ? AuditEntries.Text(at) : null,
    };
}
