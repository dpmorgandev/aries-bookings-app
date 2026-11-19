using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;

namespace Aries.Bookings.Services;

public interface IResourceService
{
    Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct);

    Task<Result<Resource>> GetAsync(Actor actor, Guid id, CancellationToken ct);

    /// <summary>RES-1; one <c>resource.created</c> audit entry in the same save (AUDIT-1).</summary>
    Task<Result<Resource>> CreateAsync(Actor actor, string typeCode, ResourceDetails details, CancellationToken ct);

    /// <summary>RES-2 (edit) and RES-1; one <c>resource.updated</c> audit entry in the same save (AUDIT-1).</summary>
    Task<Result<Resource>> UpdateAsync(Actor actor, Guid id, ResourceDetails details, CancellationToken ct);

    /// <summary>RES-2; one <c>resource.retired</c> audit entry with the (required) reason in the same save (AUDIT-1).</summary>
    Task<Result<ResourceRetirement>> RetireAsync(Actor actor, Guid id, string reason, CancellationToken ct);
}
