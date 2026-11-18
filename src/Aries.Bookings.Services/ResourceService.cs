using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class ResourceService : IResourceService
{
    public ResourceService(IResourceRepository resources)
    {
        throw new NotImplementedException();
    }

    public Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct) => throw new NotImplementedException();
}
