namespace Aries.Bookings.Api.Contracts;

/// <summary>RES-5's 201 (api-contract C8.3): the block, and the bookings it cancelled in the same transaction.</summary>
public sealed record BlockResponse(BookingResponse Block, IReadOnlyList<BookingResponse> ClashingBookings);
