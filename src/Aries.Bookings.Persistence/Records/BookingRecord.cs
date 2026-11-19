namespace Aries.Bookings.Persistence.Records;

/// <summary>A row of <c>bookings</c> (data-model C6): a booking or a block.</summary>
internal sealed class BookingRecord
{
    public Guid Id { get; set; }

    public string Kind { get; set; } = string.Empty;

    public Guid ResourceId { get; set; }

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset EndsAt { get; set; }

    public DateTimeOffset OccupiedUntil { get; set; }

    public int BufferMinutes { get; set; }

    public string Status { get; set; } = string.Empty;

    public Guid? ForUserId { get; set; }

    public Guid MadeByUserId { get; set; }

    public int? Attendees { get; set; }

    public int? SeatsAtBooking { get; set; }

    public string? Title { get; set; }

    public string? Reason { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }

    public Guid? CancelledByUserId { get; set; }

    public string? CancellationReason { get; set; }

    public DateTimeOffset? DecidedAt { get; set; }

    public Guid? DecidedByUserId { get; set; }

    public DateTimeOffset? CheckedInAt { get; set; }

    public uint Version { get; set; }
}
