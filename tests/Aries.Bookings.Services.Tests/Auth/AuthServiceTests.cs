using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Fakes;

namespace Aries.Bookings.Services.Tests.Auth;

public sealed class AuthServiceTests
{
    private static readonly Guid DemoMemberId = new("0193b2c0-0000-7000-8000-000000000111");
    private static readonly Guid DemoAdminId = new("0193b2c0-0000-7000-8000-000000000112");
    private static readonly Guid PlainMemberId = new("0193b2c0-0000-7000-8000-000000000113");

    private static AuthService ServiceWith(params User[] users) => new(new FakeUserRepository(users), new FakePasswordHasher());

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_with_the_right_password_returns_the_user()
    {
        var password = TestSecrets.NewPassword();
        var user = new UserBuilder().WithName("Ines Okoro").WithEmail("ines.okoro@example.org").WithPassword(password).Build();
        var service = ServiceWith(user);

        var result = await service.SignInAsync("ines.okoro@example.org", password, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("Ines Okoro", result.Value.Name);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_matches_the_email_ignoring_case_and_surrounding_spaces()
    {
        var password = TestSecrets.NewPassword();
        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword(password).Build();
        var service = ServiceWith(user);

        var result = await service.SignInAsync("  Ines.Okoro@Example.ORG ", password, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("ines.okoro@example.org", result.Value.Email);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_with_a_wrong_password_is_refused_with_USER_2()
    {
        var password = TestSecrets.NewPassword();
        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword(password).Build();
        var service = ServiceWith(user);

        // Her own password in the wrong case: TestSecrets always puts in an upper-case letter, so this differs.
        var result = await service.SignInAsync("ines.okoro@example.org", password.ToLowerInvariant(), TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-2", violation.RuleId);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_with_an_unknown_email_is_refused_exactly_like_a_wrong_password()
    {
        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword(TestSecrets.NewPassword()).Build();
        var service = ServiceWith(user);
        var ct = TestContext.Current.CancellationToken;
        var notHerPassword = TestSecrets.NewPassword();

        var wrongPassword = await service.SignInAsync("ines.okoro@example.org", notHerPassword, ct);
        var unknownEmail = await service.SignInAsync("nobody.here@example.org", notHerPassword, ct);

        Assert.False(unknownEmail.IsSuccess);
        Assert.Equal(wrongPassword.Violations, unknownEmail.Violations);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_of_a_deactivated_user_with_the_right_password_is_refused_exactly_like_a_wrong_password()
    {
        var password = TestSecrets.NewPassword();
        var user = new UserBuilder().WithEmail("ines.okoro@example.org").WithPassword(password).Inactive().Build();
        var service = ServiceWith(user);
        var ct = TestContext.Current.CancellationToken;

        var wrongPassword = await service.SignInAsync("ines.okoro@example.org", TestSecrets.NewPassword(), ct);
        var deactivated = await service.SignInAsync("ines.okoro@example.org", password, ct);

        Assert.False(deactivated.IsSuccess);
        Assert.Equal(wrongPassword.Violations, deactivated.Violations);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_of_a_demo_member_returns_that_member()
    {
        var demoMember = new UserBuilder().WithId(DemoMemberId).WithName("Theo Marsh").WithFlags("demo").Build();
        var service = ServiceWith(demoMember);

        var result = await service.SignInDemoAsync(DemoMemberId, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(DemoMemberId, result.Value.Id);
        Assert.Equal(Role.Member, result.Value.Role);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_of_a_demo_admin_returns_that_admin()
    {
        var demoAdmin = new UserBuilder().WithId(DemoAdminId).WithName("Greta Vale").WithEmail("greta.vale@example.org")
            .WithRole(Role.Admin).WithFlags("demo").Build();
        var service = ServiceWith(demoAdmin);

        var result = await service.SignInDemoAsync(DemoAdminId, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(Role.Admin, result.Value.Role);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_of_a_user_without_the_demo_flag_is_not_found_with_USER_2()
    {
        var plainMember = new UserBuilder().WithId(PlainMemberId).WithFlags("driver").Build();
        var service = ServiceWith(plainMember);

        var result = await service.SignInDemoAsync(PlainMemberId, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("USER-2", violation.RuleId);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_of_an_unknown_user_is_not_found_with_USER_2()
    {
        var demoMember = new UserBuilder().WithId(DemoMemberId).WithFlags("demo").Build();
        var service = ServiceWith(demoMember);

        var result = await service.SignInDemoAsync(PlainMemberId, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("USER-2", violation.RuleId);
    }
}
