namespace Aries.Bookings.Domain.Users;

public sealed class User
{
    public Guid Id => throw new NotImplementedException();

    public string Name => throw new NotImplementedException();

    public string Email => throw new NotImplementedException();

    public string PasswordHash => throw new NotImplementedException();

    public Role Role => throw new NotImplementedException();

    public IReadOnlySet<string> Flags => throw new NotImplementedException();

    public bool IsActive => throw new NotImplementedException();

    public static User Restore(
        Guid id,
        string name,
        string email,
        string passwordHash,
        Role role,
        IReadOnlySet<string> flags,
        bool isActive) => throw new NotImplementedException();
}
