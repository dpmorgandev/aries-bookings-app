using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class UserService(IUserRepository users) : IUserService
{
    /// <summary>The F3 write use cases' dependencies: the audit log, the one save (AUDIT-1) and the clock.</summary>
    public UserService(IUserRepository users, IAuditLog auditLog, IUnitOfWork unitOfWork, TimeProvider clock)
        : this(users) =>
        throw new NotImplementedException();

    public Task<Result<Page<User>>> ListAsync(Actor actor, UserQuery query, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<User>> GetAsync(Actor actor, Guid id, CancellationToken ct) => throw new NotImplementedException();

    public Task<Result<User>> CreateAsync(Actor actor, UserDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<User>> UpdateAsync(Actor actor, Guid id, UserDetails details, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task<Result<User>> DeactivateAsync(Actor actor, Guid id, string? reason, CancellationToken ct) =>
        throw new NotImplementedException();

    public async Task<Result<User>> GetCurrentUserAsync(Actor actor, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(actor.UserId, ct);
        return user is null
            ? Result<User>.Failure(new RuleViolation(
                RuleIds.User2,
                ViolationKind.NotFound,
                $"No user {actor.UserId} exists. Sign in again."))
            : Result<User>.Success(user);
    }
}
