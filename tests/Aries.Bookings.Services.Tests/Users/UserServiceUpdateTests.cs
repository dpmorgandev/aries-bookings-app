using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Users;

/// <summary>USER-1 update (<c>PUT /api/users/{id}</c>), with its AUDIT-1 entry in the same save.</summary>
public sealed class UserServiceUpdateTests
{
    private static readonly Guid InesId = new("0193b2c0-0000-7000-8000-000000000521");
    private static readonly Guid PetraId = new("0193b2c0-0000-7000-8000-000000000522");
    private static readonly Guid UnknownId = new("0193b2c0-0000-7000-8000-000000000529");

    private static User Ines() =>
        new UserBuilder().WithId(InesId).WithName("Ines Okoro").WithEmail("ines.okoro@example.org").Build();

    private static User Petra() =>
        new UserBuilder().WithId(PetraId).WithName("Petra Lind").WithEmail("petra.lind@example.org").Build();

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Update_replaces_name_email_role_and_driver_flag()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var details = new UserDetails("Ines Okoro-Hale", "ines.hale@example.org", Role.Admin, IsDriver: true);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, InesId, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Users.Committed, user => user.Id == InesId);
        Assert.Equal("Ines Okoro-Hale", stored.Name);
        Assert.Equal("ines.hale@example.org", stored.Email);
        Assert.Equal(Role.Admin, stored.Role);
        Assert.Contains(User.DriverFlag, stored.Flags);
        Assert.True(stored.IsActive);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Keeping_the_users_own_email_in_another_case_is_allowed()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var details = new UserDetails("Ines Okoro", "INES.OKORO@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, InesId, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("ines.okoro@example.org", result.Value.Email);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Email_of_another_user_is_a_USER_1_conflict_naming_the_email_and_saves_nothing()
    {
        var harness = ServiceHarness.WithUsers(Ines(), Petra());
        var details = new UserDetails("Ines Okoro", "Petra.Lind@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, InesId, details, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Contains("petra.lind@example.org", violation.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Equal("ines.okoro@example.org", Assert.Single(harness.Users.Committed, user => user.Id == InesId).Email);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Updating_an_unknown_user_is_not_found()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var details = new UserDetails("Nobody", "nobody@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, UnknownId, details, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("USER-1", violation.RuleId);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Update_records_one_user_updated_entry_with_only_the_changed_field_before_and_after()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var details = new UserDetails("Ines Okoro-Hale", "ines.okoro@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, InesId, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("user.updated", entry.Action);
        Assert.Equal("User", entry.EntityType);
        Assert.Equal(InesId, entry.EntityId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(Channel.Ui, entry.Channel);
        Assert.Equal([new FieldChange("name", "Ines Okoro", "Ines Okoro-Hale")], entry.Changes);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Save_refused_by_the_unique_email_index_is_a_USER_1_conflict_and_commits_no_entry()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        harness.UnitOfWork.FailSaveWith = new PersistenceConflictException(ConflictReason.DuplicateEmail);
        var details = new UserDetails("Ines Okoro", "ines.hale@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, InesId, details, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal("USER-1", Assert.Single(result.Violations).RuleId);
        Assert.Equal("ines.okoro@example.org", Assert.Single(harness.Users.Committed, user => user.Id == InesId).Email);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_updating_a_user_is_forbidden_with_USER_3_and_saves_nothing()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var details = new UserDetails("Ines Okoro-Hale", "ines.okoro@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.DeactivatedAdmin, InesId, details, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_changing_their_own_role_from_Admin_to_Member_is_a_USER_1_business_rule_naming_them_and_saves_nothing()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var details = new UserDetails("Greta Vale", "greta.vale@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, ServiceHarness.AdminId, details, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-1", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        Assert.Equal("You can't change your own role from Admin to Member, Greta Vale. Ask another admin to change it.", violation.Message);
        Assert.Equal(Role.Admin, Assert.Single(harness.Users.Committed, user => user.Id == ServiceHarness.AdminId).Role);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_setting_their_own_driver_flag_and_keeping_Admin_is_allowed_with_one_entry_for_isDriver()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var details = new UserDetails("Greta Vale", "greta.vale@example.org", Role.Admin, IsDriver: true);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, ServiceHarness.AdminId, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Users.Committed, user => user.Id == ServiceHarness.AdminId);
        Assert.Equal(Role.Admin, stored.Role);
        Assert.Contains(User.DriverFlag, stored.Flags);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("user.updated", entry.Action);
        Assert.Equal(ServiceHarness.AdminId, entry.EntityId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal([new FieldChange("isDriver", "false", "true")], entry.Changes);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_changing_another_admins_role_to_Member_is_allowed_with_one_entry_for_role()
    {
        var graceId = new Guid("0193b2c0-0000-7000-8000-000000000523");
        var grace = new UserBuilder().WithId(graceId).WithName("Grace Owusu").WithEmail("grace.owusu@example.org").WithRole(Role.Admin).Build();
        var harness = ServiceHarness.WithUsers(grace);
        var details = new UserDetails("Grace Owusu", "grace.owusu@example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().UpdateAsync(ServiceHarness.Admin, graceId, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(Role.Member, Assert.Single(harness.Users.Committed, user => user.Id == graceId).Role);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("user.updated", entry.Action);
        Assert.Equal(graceId, entry.EntityId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal([new FieldChange("role", "Admin", "Member")], entry.Changes);
    }
}
