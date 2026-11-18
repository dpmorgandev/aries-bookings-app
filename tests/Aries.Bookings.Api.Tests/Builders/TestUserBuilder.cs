using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Builders;

public sealed record TestUser(
    Guid Id,
    string Name,
    string Email,
    string Password,
    Role Role,
    IReadOnlyList<string> Flags,
    bool IsActive)
{
    public bool IsDriver => Flags.Contains("driver");
}

/// <summary>
/// An active Member with no flags by default. Emails are already normalised (data-model C1) and use
/// example.org, distinct from the seed's example.com accounts. Tests in one class override Id and Email. The
/// password is made at run time (<see cref="TestSecrets.NewPassword"/>), a fresh one per builder.
/// </summary>
public sealed class TestUserBuilder
{
    private Guid id = new("0193b2c0-0000-7000-8000-000000000301");
    private string name = "Rowan Pike";
    private string email = "rowan.pike@example.org";
    private string password = TestSecrets.NewPassword();
    private Role role = Role.Member;
    private string[] flags = [];
    private bool isActive = true;

    public TestUserBuilder WithId(Guid value)
    {
        id = value;
        return this;
    }

    public TestUserBuilder WithName(string value)
    {
        name = value;
        return this;
    }

    public TestUserBuilder WithEmail(string normalisedValue)
    {
        email = normalisedValue;
        return this;
    }

    public TestUserBuilder WithPassword(string value)
    {
        password = value;
        return this;
    }

    public TestUserBuilder WithRole(Role value)
    {
        role = value;
        return this;
    }

    public TestUserBuilder WithFlags(params string[] values)
    {
        flags = values;
        return this;
    }

    public TestUserBuilder Inactive()
    {
        isActive = false;
        return this;
    }

    public TestUser Build() => new(id, name, email, password, role, flags, isActive);
}
