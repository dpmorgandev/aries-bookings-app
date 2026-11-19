using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Tests.Builders;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Domain.Tests.Users;

/// <summary>
/// USER-1 (create and edit; the email is the case-insensitive unique key, data-model C1) and USER-3 (deactivate,
/// never delete) at their edges.
/// </summary>
public sealed class UserTests
{
    private static readonly Guid NewId = new("0193b2c0-0000-7000-8000-000000000061");

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Create_returns_an_active_user_with_the_given_id_name_and_role()
    {
        var result = User.Create(NewId, "Ines Okoro", "ines.okoro@example.org", Role.Admin, isDriver: false);

        Assert.True(result.IsSuccess);
        Assert.Equal(NewId, result.Value.Id);
        Assert.Equal("Ines Okoro", result.Value.Name);
        Assert.Equal(Role.Admin, result.Value.Role);
        Assert.True(result.Value.IsActive);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Create_as_a_driver_carries_the_driver_flag()
    {
        var result = User.Create(NewId, "Ines Okoro", "ines.okoro@example.org", Role.Member, isDriver: true);

        Assert.True(result.IsSuccess);
        Assert.Equal([User.DriverFlag], result.Value.Flags);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Create_not_as_a_driver_carries_no_flag()
    {
        var result = User.Create(NewId, "Ines Okoro", "ines.okoro@example.org", Role.Member, isDriver: false);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Flags);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Create_stores_the_email_trimmed_and_lower_cased()
    {
        var result = User.Create(NewId, "Ines Okoro", "  Ines.Okoro@Example.ORG ", Role.Member, isDriver: false);

        Assert.True(result.IsSuccess);
        Assert.Equal("ines.okoro@example.org", result.Value.Email);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Emails_differing_only_in_case_have_the_same_key()
    {
        Assert.Equal(User.NormaliseEmail("ines.okoro@example.org"), User.NormaliseEmail("INES.Okoro@Example.org"));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Emails_differing_only_in_surrounding_spaces_have_the_same_key()
    {
        Assert.Equal("ines.okoro@example.org", User.NormaliseEmail(" ines.okoro@example.org  "));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Emails_differing_by_one_character_have_different_keys()
    {
        Assert.NotEqual(User.NormaliseEmail("ines.okoro@example.org"), User.NormaliseEmail("ines.okoro1@example.org"));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Update_replaces_name_email_role_and_driver_flag_and_keeps_id_hash_and_active()
    {
        var storedHash = TestSecrets.NewPasswordHash();
        var user = new UserBuilder().WithId(NewId).WithPasswordHash(storedHash).Build();

        var result = user.Update("Ines Okoro-Hale", "Ines.Hale@Example.org", Role.Admin, isDriver: true);

        Assert.True(result.IsSuccess);
        Assert.Equal(NewId, result.Value.Id);
        Assert.Equal("Ines Okoro-Hale", result.Value.Name);
        Assert.Equal("ines.hale@example.org", result.Value.Email);
        Assert.Equal(Role.Admin, result.Value.Role);
        Assert.Contains(User.DriverFlag, result.Value.Flags);
        Assert.Equal(storedHash, result.Value.PasswordHash);
        Assert.True(result.Value.IsActive);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public void Update_clearing_the_driver_flag_keeps_the_users_other_flags()
    {
        var user = new UserBuilder().WithFlags(User.DemoFlag, User.DriverFlag).Build();

        var result = user.Update("Rowan Pike", "rowan.pike@example.org", Role.Member, isDriver: false);

        Assert.True(result.IsSuccess);
        Assert.Equal([User.DemoFlag], result.Value.Flags);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public void Deactivating_an_active_user_makes_it_inactive()
    {
        var user = new UserBuilder().Build();

        var result = user.Deactivate();

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.IsActive);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public void Deactivation_keeps_every_other_field_so_history_stays()
    {
        var storedHash = TestSecrets.NewPasswordHash();
        var user = new UserBuilder().WithId(NewId).WithName("Ben Ashworth").WithEmail("ben.ashworth@example.org")
            .WithPasswordHash(storedHash).WithRole(Role.Admin).WithFlags(User.DriverFlag).Build();

        var result = user.Deactivate();

        Assert.True(result.IsSuccess);
        Assert.Equal(NewId, result.Value.Id);
        Assert.Equal("Ben Ashworth", result.Value.Name);
        Assert.Equal("ben.ashworth@example.org", result.Value.Email);
        Assert.Equal(storedHash, result.Value.PasswordHash);
        Assert.Equal(Role.Admin, result.Value.Role);
        Assert.Equal([User.DriverFlag], result.Value.Flags);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public void Deactivating_an_inactive_user_is_a_USER_3_conflict_naming_the_user()
    {
        var user = new UserBuilder().WithName("Ben Ashworth").Inactive().Build();

        var result = user.Deactivate();

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Contains("Ben Ashworth", violation.Message, StringComparison.Ordinal);
    }
}
