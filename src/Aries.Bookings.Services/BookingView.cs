using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

/// <summary>Someone named on a booking (api-contract C9's <c>{id, name}</c>).</summary>
public sealed record UserSummary(Guid Id, string Name);

/// <summary>
/// A booking with what api-contract C9's <c>Booking</c> shows beside it: its resource, who it is for (null for a block),
/// who made it, and who cancelled it.
/// </summary>
public sealed record BookingView(
    Booking Booking,
    Resource Resource,
    UserSummary? BookedFor,
    UserSummary BookedBy,
    UserSummary? CancelledBy);
