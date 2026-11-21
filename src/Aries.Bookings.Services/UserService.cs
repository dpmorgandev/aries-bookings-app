using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class UserService(IUserRepository users, IAuditLog auditLog, IUnitOfWork unitOfWork, TimeProvider clock) : IUserService
{
    private static readonly IReadOnlyDictionary<string, string?> NoFields = new Dictionary<string, string?>();

    /// <summary>The read-only use cases need only the repository; the write use cases need the wider constructor.</summary>
    public UserService(IUserRepository users)
        : this(users, null!, null!, TimeProvider.System)
    {
    }

    public async Task<Result<Page<User>>> ListAsync(Actor actor, UserQuery query, CancellationToken ct) =>
        actor.ForbiddenAdminRead() is { } forbidden
            ? Result<Page<User>>.Failure(forbidden)
            : Result<Page<User>>.Success(await users.ListAsync(query, ct));

    public async Task<Result<User>> GetAsync(Actor actor, Guid id, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(id, ct);
        return user is null ? NotFound(RuleIds.User1, id) : Result<User>.Success(user);
    }

    public async Task<Result<User>> CreateAsync(Actor actor, UserDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<User>.Failure(forbidden);
        }

        var email = User.NormaliseEmail(details.Email);
        if (await users.FindByEmailAsync(email, ct) is not null)
        {
            return DuplicateEmail(details.Email);
        }

        var created = User.Create(Guid.CreateVersion7(now), details.Name, details.Email, details.Role, details.IsDriver);
        if (!created.IsSuccess)
        {
            return created;
        }

        users.Add(created.Value);
        var changes = AuditEntries.Diff(NoFields, Fields(created.Value));
        auditLog.Add(AuditEntries.For(actor, now, new AuditTarget("user.created", "User", created.Value.Id), changes));
        return await SaveAsync(created.Value, details.Email, ct);
    }

    public async Task<Result<User>> UpdateAsync(Actor actor, Guid id, UserDetails details, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<User>.Failure(forbidden);
        }

        var user = await users.GetByIdAsync(id, ct);
        if (user is null)
        {
            return NotFound(RuleIds.User1, id);
        }

        var email = User.NormaliseEmail(details.Email);
        if (await users.FindByEmailAsync(email, ct) is { } holder && holder.Id != id)
        {
            return DuplicateEmail(details.Email);
        }

        // USER-1 (F3/9): an admin can't remove their own admin access, so the last active admin always stays.
        if (id == actor.UserId && user.Role == Role.Admin && details.Role == Role.Member)
        {
            return Refused(RuleIds.User1, SignedDetails.OwnDemotion(user.Name));
        }

        var updated = user.Update(details.Name, details.Email, details.Role, details.IsDriver);
        if (!updated.IsSuccess)
        {
            return updated;
        }

        users.Update(updated.Value);
        var changes = AuditEntries.Diff(Fields(user), Fields(updated.Value));
        auditLog.Add(AuditEntries.For(actor, now, new AuditTarget("user.updated", "User", id), changes));
        return await SaveAsync(updated.Value, details.Email, ct);
    }

    public async Task<Result<User>> DeactivateAsync(Actor actor, Guid id, string? reason, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
        {
            return Result<User>.Failure(forbidden);
        }

        var user = await users.GetByIdAsync(id, ct);
        if (user is null)
        {
            return NotFound(RuleIds.User3, id);
        }

        // USER-3 (F3/9): an admin can't deactivate their own account, so the last active admin always stays.
        if (id == actor.UserId)
        {
            return Refused(RuleIds.User3, SignedDetails.OwnDeactivation(user.Name));
        }

        var deactivated = user.Deactivate();
        if (!deactivated.IsSuccess)
        {
            return deactivated;
        }

        users.Update(deactivated.Value);
        var changes = AuditEntries.Diff(Fields(user), Fields(deactivated.Value));
        auditLog.Add(AuditEntries.For(actor, now, new AuditTarget("user.deactivated", "User", id), changes, reason));
        return await SaveAsync(deactivated.Value, user.Email, ct);
    }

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

    private static Dictionary<string, string?> Fields(User user) => new()
    {
        ["name"] = user.Name,
        ["email"] = user.Email,
        ["role"] = user.Role.ToString(),
        ["isDriver"] = AuditEntries.Text(user.Flags.Contains(User.DriverFlag)),
        ["active"] = AuditEntries.Text(user.IsActive),
    };

    private static Result<User> NotFound(string ruleId, Guid id) => Result<User>.Failure(new RuleViolation(
        ruleId,
        ViolationKind.NotFound,
        $"No user {id} exists. Check the id, or pick the user from the users list."));

    private static Result<User> DuplicateEmail(string requestEmail) => Result<User>.Failure(new RuleViolation(
        RuleIds.User1, ViolationKind.Conflict, SignedDetails.EmailAlreadyUsed(requestEmail)));

    private static Result<User> Refused(string ruleId, string detail) =>
        Result<User>.Failure(new RuleViolation(ruleId, ViolationKind.BusinessRule, detail));

    /// <summary>
    /// The one save: the user and its audit entry commit together; the unique email index is the backstop for a race
    /// (23505), answered with <paramref name="requestEmail"/> as sent.
    /// </summary>
    private async Task<Result<User>> SaveAsync(User user, string requestEmail, CancellationToken ct)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return Result<User>.Success(user);
        }
        catch (PersistenceConflictException conflict) when (conflict.Reason == ConflictReason.DuplicateEmail)
        {
            return DuplicateEmail(requestEmail);
        }
    }
}
