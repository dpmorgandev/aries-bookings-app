namespace Aries.Bookings.Api.Contracts;

/// <summary>A future active booking a proposed constraint set would break, with each rule it breaks (CON-11).</summary>
public sealed record BrokenBookingResponse(BookingResponse Booking, IReadOnlyList<ViolationResponse> Violations);
