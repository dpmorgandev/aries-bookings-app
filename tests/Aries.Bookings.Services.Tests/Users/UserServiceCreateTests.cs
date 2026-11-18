using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Users;

/// <summary>USER-1 create, with its AUDIT-1 entry in the same save (architecture C7).</summary>
public sealed class UserServiceCreateTests
{
    private static readonly Guid ExistingUserId = new("0193b2c0-0000-7000-8000-000000000511");

    private static readonly UserDetails InesAsDriver = new("Ines Okoro", "ines.okoro@example.org", Role.Member, IsDriver: true);

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_creates_an_active_member_with_the_given_name_email_role_and_driver_flag()
    {
        var harness = ServiceHarness.WithUsers();

        var result = await harness.UserService().CreateAsync(ServiceHarness.Admin, InesAsDriver, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Users.Committed, user => user.Id == result.Value.Id);
        Assert.Equal("Ines Okoro", stored.Name);
        Assert.Equal("ines.okoro@example.org", stored.Email);
        Assert.Equal(Role.Member, stored.Role);
        Assert.Contains(User.DriverFlag, stored.Flags);
        Assert.True(stored.IsActive);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Created_user_gets_a_version_7_id_made_from_the_clock()
    {
        var harness = ServiceHarness.WithUsers();

        var result = await harness.UserService().CreateAsync(ServiceHarness.Admin, InesAsDriver, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        ServiceHarness.AssertVersion7From(TestClock.Now, result.Value.Id);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Created_users_email_is_stored_trimmed_and_lower_cased()
    {
        var harness = ServiceHarness.WithUsers();
        var details = InesAsDriver with { Email = "  Ines.Okoro@Example.ORG " };

        var result = await harness.UserService().CreateAsync(ServiceHarness.Admin, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("ines.okoro@example.org", result.Value.Email);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Email_already_used_in_another_case_is_a_USER_1_conflict_naming_the_email_and_saves_nothing()
    {
        var existing = new UserBuilder().WithId(ExistingUserId).WithName("Petra Lind").WithEmail("petra.lind@example.org").Build();
        var harness = ServiceHarness.WithUsers(existing);
        var details = new UserDetails("Petra Lindqvist", "Petra.Lind@Example.org", Role.Member, IsDriver: false);

        var result = await harness.UserService().CreateAsync(ServiceHarness.Admin, details, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Contains("petra.lind@example.org", violation.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Create_records_one_user_created_entry_with_actor_time_channel_and_fields()
    {
        var harness = ServiceHarness.WithUsers();

        var result = await harness.UserService().CreateAsync(ServiceHarness.Admin, InesAsDriver, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Null(entry.OnBehalfOfUserId);
        Assert.Equal(Channel.Ui, entry.Channel);
        Assert.Equal("user.created", entry.Action);
        Assert.Equal("User", entry.EntityType);
        Assert.Equal(result.Value.Id, entry.EntityId);
        Assert.Null(entry.ResourceId);
        Assert.Contains(new FieldChange("name", null, "Ines Okoro"), entry.Changes);
        Assert.Contains(new FieldChange("email", null, "ines.okoro@example.org"), entry.Changes);
        Assert.Null(entry.Reason);
        Assert.Null(entry.AssistantMessageId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Create_commits_the_user_and_its_entry_in_one_save()
    {
        var harness = ServiceHarness.WithUsers();

        var result = await harness.UserService().CreateAsync(ServiceHarness.Admin, InesAsDriver, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        Assert.Contains(harness.Users.Committed, user => user.Id == result.Value.Id);
        Assert.Single(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Save_refused_by_the_unique_email_index_is_a_USER_1_conflict_and_commits_no_entry()
    {
        var harness = ServiceHarness.WithUsers();
        harness.UnitOfWork.FailSaveWith = new PersistenceConflictException(ConflictReason.DuplicateEmail);

        var result = await harness.UserService().CreateAsync(ServiceHarness.Admin, InesAsDriver, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.DoesNotContain(harness.Users.Committed, user => user.Email == "ines.okoro@example.org");
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_creating_a_user_is_forbidden_with_USER_3_and_saves_nothing()
    {
        var harness = ServiceHarness.WithUsers();

        var result = await harness.UserService().CreateAsync(ServiceHarness.DeactivatedAdmin, InesAsDriver, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }
}
