using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class AuthService(IUserRepository users, IPasswordHasher passwordHasher) : IAuthService
{
    public async Task<Result<User>> SignInAsync(string email, string password, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(email.Trim().ToLowerInvariant(), ct);
        var accepted = user is { IsActive: true } && passwordHasher.Verify(user.PasswordHash, password);

        // One failure for an unknown email, a wrong password and a deactivated user: no account probing (USER-2, USER-3).
        return accepted
            ? Result<User>.Success(user!)
            : Result<User>.Failure(new RuleViolation(
                RuleIds.User2,
                ViolationKind.Forbidden,
                "The email or password is wrong. Check both and try again."));
    }

    public async Task<Result<User>> SignInDemoAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct);
        if (user is not { IsActive: true } || !user.Flags.Contains(User.DemoFlag))
        {
            return Result<User>.Failure(new RuleViolation(
                RuleIds.User2,
                ViolationKind.NotFound,
                $"No demo account {userId} exists. Pick one from the demo account list."));
        }

        return Result<User>.Success(user);
    }
}
