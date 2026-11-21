using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The activity read (AUDIT-2): filtered, newest first and paged in the database. Reads write no entry.</summary>
public sealed class ActivityService : IActivityService
{
    public ActivityService(IActivityRepository entries) => throw new NotImplementedException();

    public Task<Result<Page<ActivityEntryView>>> ListAsync(Actor actor, ActivityQuery query, CancellationToken ct) =>
        throw new NotImplementedException();
}
