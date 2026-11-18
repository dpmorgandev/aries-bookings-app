using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Users;

/// <summary>USER-3 (<c>POST /api/users/{id}/deactivation</c>): deactivate, never delete; AUDIT-1 records the reason.</summary>
public sealed class UserServiceDeactivateTests
{
    private static readonly Guid BenId = new("0193b2c0-0000-7000-8000-000000000531");
    private static readonly Guid UnknownId = new("0193b2c0-0000-7000-8000-000000000539");

    private static User Ben() =>
        new UserBuilder().WithId(BenId).WithName("Ben Ashworth").WithEmail("ben.ashworth@example.org").WithFlags(User.DriverFlag).Build();

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivation_makes_the_user_inactive_and_keeps_the_user_and_every_other_field()
    {
        var harness = ServiceHarness.WithUsers(Ben());
        var before = harness.Users.Committed.Count;

        var result = await harness.UserService().DeactivateAsync(ServiceHarness.Admin, BenId, "Left the company", TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(before, harness.Users.Committed.Count);
        var stored = Assert.Single(harness.Users.Committed, user => user.Id == BenId);
        Assert.False(stored.IsActive);
        Assert.Equal("Ben Ashworth", stored.Name);
        Assert.Equal("ben.ashworth@example.org", stored.Email);
        Assert.Contains(User.DriverFlag, stored.Flags);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivating_an_inactive_user_is_a_USER_3_conflict_and_saves_nothing()
    {
        var inactive = new UserBuilder().WithId(BenId).WithName("Ben Ashworth").WithEmail("ben.ashworth@example.org").Inactive().Build();
        var harness = ServiceHarness.WithUsers(inactive);

        var result = await harness.UserService().DeactivateAsync(ServiceHarness.Admin, BenId, "Left the company", TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivating_an_unknown_user_is_not_found()
    {
        var harness = ServiceHarness.WithUsers(Ben());

        var result = await harness.UserService().DeactivateAsync(ServiceHarness.Admin, UnknownId, "Left the company", TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("USER-3", violation.RuleId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "USER-3")]
    public async Task Deactivation_records_one_user_deactivated_entry_with_the_reason_in_the_same_save()
    {
        var harness = ServiceHarness.WithUsers(Ben());

        var result = await harness.UserService().DeactivateAsync(ServiceHarness.Admin, BenId, "Left the company", TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("user.deactivated", entry.Action);
        Assert.Equal("User", entry.EntityType);
        Assert.Equal(BenId, entry.EntityId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(Channel.Ui, entry.Channel);
        Assert.Equal("Left the company", entry.Reason);
        Assert.NotEmpty(entry.Changes);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_deactivating_a_user_is_forbidden_with_USER_3_and_saves_nothing()
    {
        var harness = ServiceHarness.WithUsers(Ben());

        var result = await harness.UserService().DeactivateAsync(ServiceHarness.DeactivatedAdmin, BenId, "Left the company", TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.True(Assert.Single(harness.Users.Committed, user => user.Id == BenId).IsActive);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Admin_deactivating_their_own_account_is_a_USER_3_business_rule_naming_them_and_saves_nothing()
    {
        var harness = ServiceHarness.WithUsers(Ben());

        var result = await harness.UserService().DeactivateAsync(ServiceHarness.Admin, ServiceHarness.AdminId, "Leaving the company", TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        Assert.Equal("You can't deactivate your own account, Greta Vale. Ask another admin to deactivate it.", violation.Message);
        Assert.True(Assert.Single(harness.Users.Committed, user => user.Id == ServiceHarness.AdminId).IsActive);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Admin_deactivating_another_admin_is_allowed_and_records_the_reason()
    {
        var graceId = new Guid("0193b2c0-0000-7000-8000-000000000533");
        var grace = new UserBuilder().WithId(graceId).WithName("Grace Owusu").WithEmail("grace.owusu@example.org").WithRole(Role.Admin).Build();
        var harness = ServiceHarness.WithUsers(grace);

        var result = await harness.UserService().DeactivateAsync(ServiceHarness.Admin, graceId, "Contract ended", TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Users.Committed, user => user.Id == graceId);
        Assert.False(stored.IsActive);
        Assert.Equal(Role.Admin, stored.Role);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("user.deactivated", entry.Action);
        Assert.Equal(graceId, entry.EntityId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal("Contract ended", entry.Reason);
        Assert.Equal([new FieldChange("active", "true", "false")], entry.Changes);
    }
}
