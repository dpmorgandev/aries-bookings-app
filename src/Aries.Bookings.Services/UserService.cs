using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class UserService(IUserRepository users) : IUserService
{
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
