namespace Aries.Bookings.Domain.Bookings;

/// <summary>A row of <c>bookings</c> is a booking or an admin's maintenance block (RES-5, data-model C2).</summary>
public enum BookingKind
{
    Booking,
    Block,
}
