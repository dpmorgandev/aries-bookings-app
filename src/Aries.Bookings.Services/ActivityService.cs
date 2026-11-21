using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

/// <summary>The activity read (AUDIT-2): filtered, newest first and paged in the database. Reads write no entry.</summary>
public sealed class ActivityService(IActivityRepository entries) : IActivityService
{
    public async Task<Result<Page<ActivityEntryView>>> ListAsync(Actor actor, ActivityQuery query, CancellationToken ct)
    {
        if (actor.Role == Role.Admin)
        {
            return Result<Page<ActivityEntryView>>.Success(await entries.ListAsync(query, ct));
        }

        if (query.UserId is { } userId && userId != actor.UserId)
        {
            return Result<Page<ActivityEntryView>>.Failure(new RuleViolation(
                RuleIds.Audit2,
                ViolationKind.Forbidden,
                "You can read only your own activity, so another person's entries are not available to you. Remove the userId filter, or sign in as an Admin."));
        }

        return Result<Page<ActivityEntryView>>.Success(await entries.ListAsync(query with { UserId = actor.UserId }, ct));
    }
}
