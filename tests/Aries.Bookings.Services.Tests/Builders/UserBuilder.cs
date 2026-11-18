using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services.Tests.Builders;

/// <summary>An active Member with no flags by default. The hash is the fake hasher's form of the password.</summary>
public sealed class UserBuilder
{
    public const string DefaultPassword = "Rowan-Test-Pass-41";

    private Guid id = new("0193b2c0-0000-7000-8000-000000000101");
    private string name = "Rowan Pike";
    private string email = "rowan.pike@example.org";
    private string passwordHash = FakePasswordHasherForm(DefaultPassword);
    private Role role = Role.Member;
    private HashSet<string> flags = [];
    private bool isActive = true;

    public static string FakePasswordHasherForm(string password) => "fake-hash:" + password;

    public UserBuilder WithId(Guid value)
    {
        id = value;
        return this;
    }

    public UserBuilder WithName(string value)
    {
        name = value;
        return this;
    }

    public UserBuilder WithEmail(string normalisedValue)
    {
        email = normalisedValue;
        return this;
    }

    public UserBuilder WithPassword(string value)
    {
        passwordHash = FakePasswordHasherForm(value);
        return this;
    }

    public UserBuilder WithRole(Role value)
    {
        role = value;
        return this;
    }

    public UserBuilder WithFlags(params string[] values)
    {
        flags = [.. values];
        return this;
    }

    public UserBuilder Inactive()
    {
        isActive = false;
        return this;
    }

    public User Build() => User.Restore(id, name, email, passwordHash, role, flags, isActive);
}
