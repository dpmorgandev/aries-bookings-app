using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class ResourceService(IResourceRepository resources) : IResourceService
{
    public async Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct)
    {
        // Members never see retired resources, whatever they ask for (api-contract C8.3).
        var allowed = query with { IncludeRetired = query.IncludeRetired && actor.Role == Role.Admin };
        return Result<Page<Resource>>.Success(await resources.ListAsync(allowed, ct));
    }
}
