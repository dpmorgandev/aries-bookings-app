using Aries.Bookings.Domain.Common;

namespace Aries.Bookings.Domain.Users;

public sealed class User
{
    /// <summary>The flag the demo picker lists (architecture C9).</summary>
    public const string DemoFlag = "demo";

    /// <summary>The flag that CON-6 asks for and the API shows as <c>isDriver</c>.</summary>
    public const string DriverFlag = "driver";

    private User(Guid id, string name, string email, string passwordHash, Role role, IReadOnlySet<string> flags, bool isActive)
    {
        Id = id;
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        Flags = flags;
        IsActive = isActive;
    }

    public Guid Id { get; }

    public string Name { get; }

    public string Email { get; }

    public string PasswordHash { get; }

    public Role Role { get; }

    public IReadOnlySet<string> Flags { get; }

    public bool IsActive { get; }

    /// <summary>USER-1's case-insensitive key: the email trimmed and lower-cased (data-model C1).</summary>
    public static string NormaliseEmail(string email) => email.Trim().ToLowerInvariant();

    /// <summary>
    /// USER-1: a new active user with the email normalised; <paramref name="isDriver"/> sets the driver flag. The account
    /// has no password: its empty hash verifies against nothing (USER-2), so it can't sign in.
    /// </summary>
    public static Result<User> Create(Guid id, string name, string email, Role role, bool isDriver)
    {
        var flags = WithDriverFlag(new HashSet<string>(), isDriver);
        return Result<User>.Success(new User(id, name, NormaliseEmail(email), string.Empty, role, flags, isActive: true));
    }

    /// <summary>USER-1: the editable fields replaced; the email normalised. Id, hash, other flags and IsActive stay.</summary>
    public Result<User> Update(string name, string email, Role role, bool isDriver) =>
        Result<User>.Success(new User(Id, name, NormaliseEmail(email), PasswordHash, role, WithDriverFlag(Flags, isDriver), IsActive));

    /// <summary>USER-3: deactivated, never deleted; a second deactivation is a 409 conflict.</summary>
    public Result<User> Deactivate() => IsActive
        ? Result<User>.Success(new User(Id, Name, Email, PasswordHash, Role, Flags, isActive: false))
        : Result<User>.Failure(new RuleViolation(
            RuleIds.User3,
            ViolationKind.Conflict,
            $"{Name} is already deactivated, so nothing changed. Pick an active user to deactivate."));

    public static User Restore(
        Guid id,
        string name,
        string email,
        string passwordHash,
        Role role,
        IReadOnlySet<string> flags,
        bool isActive) =>
        new(id, name, email, passwordHash, role, flags, isActive);

    private static HashSet<string> WithDriverFlag(IReadOnlySet<string> flags, bool isDriver)
    {
        var updated = new HashSet<string>(flags, StringComparer.Ordinal);
        if (isDriver)
        {
            updated.Add(DriverFlag);
        }
        else
        {
            updated.Remove(DriverFlag);
        }

        return updated;
    }
}
