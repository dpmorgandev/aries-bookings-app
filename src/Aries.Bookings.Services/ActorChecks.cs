using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

internal static class ActorChecks
{
    /// <summary>USER-3: what a write by a deactivated actor is refused with (architecture C8).</summary>
    public static RuleViolation Deactivated { get; } = new(RuleIds.User3, ViolationKind.Forbidden, SignedDetails.DeactivatedActor);

    /// <summary>
    /// USER-2: the admin reads (utilisation, the user list) refuse a Member in the use case, not only at the route's role
    /// check, because the assistant calls the use case directly (AGENT-2). Null means the actor is an Admin.
    /// </summary>
    public static RuleViolation? ForbiddenAdminRead(this Actor actor) =>
        actor.Role == Role.Admin ? null : new RuleViolation(RuleIds.User2, ViolationKind.Forbidden, SignedDetails.AdminOnly);

    /// <summary>
    /// USER-3: a write reloads its actor, so a token issued before deactivation stops working for writes at once
    /// (architecture C8). Null means the actor may write.
    /// </summary>
    public static async Task<RuleViolation?> ForbiddenWriteAsync(this IUserRepository users, Actor actor, CancellationToken ct) =>
        await users.ActiveUserAsync(actor, ct) is null ? Deactivated : null;

    /// <summary>The actor's own user row, or null when it is missing or deactivated (USER-3).</summary>
    public static async Task<User?> ActiveUserAsync(this IUserRepository users, Actor actor, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(actor.UserId, ct);
        return user is { IsActive: true } ? user : null;
    }
}
