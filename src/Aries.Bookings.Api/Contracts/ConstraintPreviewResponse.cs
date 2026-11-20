namespace Aries.Bookings.Api.Contracts;

/// <summary>CON-11's answer (api-contract C8.5): the bookings the proposed set would break; nothing was saved.</summary>
public sealed record ConstraintPreviewResponse(IReadOnlyList<BrokenBookingResponse> BrokenBookings);
