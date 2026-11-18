using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class ResourceService(IResourceRepository resources) : IResourceService
{
    /// <summary>The F3 write use cases' dependencies: users (to reload the actor, USER-3), the audit log, the one save and the clock.</summary>
    public ResourceService(
        IResourceRepository resources, IUserRepository users, IAuditLog auditLog, IUnitOfWork unitOfWork, TimeProvider clock)
        : this(resources) =>
        throw new NotImplementedException();

    public Task<Result<Resource>> GetAsync(Actor actor, Guid id, CancellationToken ct) => throw new NotImplementedException();

    public Task<Result<Resource>> CreateAsync(Actor actor, string typeCode, ResourceDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<Resource>> UpdateAsync(Actor actor, Guid id, ResourceDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<ResourceRetirement>> RetireAsync(Actor actor, Guid id, string reason, CancellationToken ct) =>
        throw new NotImplementedException();

    public async Task<Result<Page<Resource>>> ListAsync(Actor actor, ResourceQuery query, CancellationToken ct)
    {
        // Members never see retired resources, whatever they ask for (api-contract C8.3).
        var allowed = query with { IncludeRetired = query.IncludeRetired && actor.Role == Role.Admin };
        return Result<Page<Resource>>.Success(await resources.ListAsync(allowed, ct));
    }
}
