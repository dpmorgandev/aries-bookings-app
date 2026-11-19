using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

/// <summary>
/// RES-2's answer to a retirement: the retired resource. The future bookings it affects join this record when
/// bookings exist (F4); api-contract C8.3's <c>affectedBookings</c>.
/// </summary>
public sealed record ResourceRetirement(Resource Resource)
{
    /// <summary>RES-2 (F4): the resource's future active bookings, listed for the admin to cancel or keep; none is cancelled.</summary>
    public IReadOnlyList<BookingView> AffectedBookings => throw new NotImplementedException();
}
