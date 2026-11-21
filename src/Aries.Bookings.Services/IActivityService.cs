using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Services;

public interface IActivityService
{
    /// <summary>AUDIT-2: an admin reads anyone's entries; a Member their own only, and another <c>UserId</c> is <c>Forbidden</c>.</summary>
    Task<Result<Page<ActivityEntryView>>> ListAsync(Actor actor, ActivityQuery query, CancellationToken ct);
}
