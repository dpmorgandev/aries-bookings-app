using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

public interface IResourceService
{
    Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct);
}
