using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

public interface IUserService
{
    Task<Result<User>> GetCurrentUserAsync(Actor actor, CancellationToken ct);

    Task<Result<Page<User>>> ListAsync(Actor actor, UserQuery query, CancellationToken ct);

    Task<Result<User>> GetAsync(Actor actor, Guid id, CancellationToken ct);

    /// <summary>USER-1; one <c>user.created</c> audit entry in the same save (AUDIT-1).</summary>
    Task<Result<User>> CreateAsync(Actor actor, UserDetails details, CancellationToken ct);

    /// <summary>USER-1; one <c>user.updated</c> audit entry in the same save (AUDIT-1).</summary>
    Task<Result<User>> UpdateAsync(Actor actor, Guid id, UserDetails details, CancellationToken ct);

    /// <summary>USER-3; one <c>user.deactivated</c> audit entry with the reason in the same save (AUDIT-1).</summary>
    Task<Result<User>> DeactivateAsync(Actor actor, Guid id, string? reason, CancellationToken ct);
}
