namespace Aries.Bookings.Services;

/// <summary>RES-5's answer (api-contract C8.3): the block, and the bookings it cancelled in the same save.</summary>
public sealed record BlockCreation(BookingView Block, IReadOnlyList<BookingView> ClashingBookings);
