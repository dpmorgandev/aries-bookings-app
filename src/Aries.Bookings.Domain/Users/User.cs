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
