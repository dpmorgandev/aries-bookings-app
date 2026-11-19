namespace Aries.Bookings.Domain.Bookings;

/// <summary>Data-model C2. <b>Active</b> = <see cref="Pending"/> or <see cref="Confirmed"/>: only active rows hold their slot (BOOK-1).</summary>
public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Rejected,
    Released,
}
