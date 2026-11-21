namespace Aries.Bookings.Persistence.Records;

/// <summary>A row of <c>catering_orders</c> (data-model C6): RES-4's order, a child of its room booking.</summary>
internal sealed class CateringOrderRecord
{
    public Guid Id { get; set; }

    public Guid BookingId { get; set; }

    public Guid CateringItemId { get; set; }

    public int Headcount { get; set; }

    public string? Notes { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }
}
