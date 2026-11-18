using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

internal static class ActorChecks
{
    /// <summary>
    /// USER-3: a write reloads its actor, so a token issued before deactivation stops working for writes at once
    /// (architecture C8). Null means the actor may write.
    /// </summary>
    public static async Task<RuleViolation?> ForbiddenWriteAsync(this IUserRepository users, Actor actor, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(actor.UserId, ct);
        return user is { IsActive: true }
            ? null
            : new RuleViolation(
                RuleIds.User3,
                ViolationKind.Forbidden,
                "Your account is deactivated, so it can't make changes. Sign in with an active account to continue.");
    }
}
