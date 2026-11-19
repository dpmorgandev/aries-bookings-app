using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

/// <summary>
/// RES-2's answer to a retirement (api-contract C8.3): the retired resource and its future active bookings, listed for
/// the admin to cancel or keep. None is cancelled.
/// </summary>
public sealed record ResourceRetirement(Resource Resource, IReadOnlyList<BookingView> AffectedBookings);
