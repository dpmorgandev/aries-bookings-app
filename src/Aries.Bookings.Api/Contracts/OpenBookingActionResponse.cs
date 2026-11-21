namespace Aries.Bookings.Api.Contracts;

/// <summary>Open this booking's card.</summary>
public sealed record OpenBookingActionResponse(Guid BookingId) : UiActionResponse;
