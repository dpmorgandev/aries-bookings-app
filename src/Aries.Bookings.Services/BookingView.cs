using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

/// <summary>Someone named on a booking (api-contract C9's <c>{id, name}</c>).</summary>
public sealed record UserSummary(Guid Id, string Name);

/// <summary>A booking's catering order with its menu item's name (api-contract C9 amendment AC's <c>Booking.catering</c>).</summary>
public sealed record CateringView(CateringOrder Order, string ItemName);

/// <summary>
/// A booking with what api-contract C9's <c>Booking</c> shows beside it: its resource, who it is for (null for a block),
/// who made it, who cancelled it, and its catering order (RES-4; null when it has none).
/// </summary>
public sealed record BookingView(
    Booking Booking,
    Resource Resource,
    UserSummary? BookedFor,
    UserSummary BookedBy,
    UserSummary? CancelledBy,
    CateringView? Catering = null);
