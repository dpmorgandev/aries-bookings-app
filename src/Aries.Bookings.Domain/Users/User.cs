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
    public static string NormaliseEmail(string email) => throw new NotImplementedException();

    /// <summary>USER-1: a new active user with the email normalised; <paramref name="isDriver"/> sets the driver flag.</summary>
    public static Result<User> Create(Guid id, string name, string email, Role role, bool isDriver) =>
        throw new NotImplementedException();

    /// <summary>USER-1: the editable fields replaced; the email normalised. Id, hash, other flags and IsActive stay.</summary>
    public Result<User> Update(string name, string email, Role role, bool isDriver) => throw new NotImplementedException();

    /// <summary>USER-3: deactivated, never deleted; a second deactivation is a 409 conflict.</summary>
    public Result<User> Deactivate() => throw new NotImplementedException();

    public static User Restore(
        Guid id,
        string name,
        string email,
        string passwordHash,
        Role role,
        IReadOnlySet<string> flags,
        bool isActive) =>
        new(id, name, email, passwordHash, role, flags, isActive);
}
