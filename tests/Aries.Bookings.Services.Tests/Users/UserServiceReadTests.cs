using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Users;

/// <summary>The admin reads of api-contract C8.2: list and get. Reads never write an audit entry (AUDIT-1).</summary>
public sealed class UserServiceReadTests
{
    private static readonly Guid InesId = new("0193b2c0-0000-7000-8000-000000000541");
    private static readonly Guid LucyId = new("0193b2c0-0000-7000-8000-000000000542");
    private static readonly Guid UnknownId = new("0193b2c0-0000-7000-8000-000000000549");

    private static User Ines() =>
        new UserBuilder().WithId(InesId).WithName("Ines Okoro").WithEmail("ines.okoro@example.org").Build();

    private static User FormerMember() =>
        new UserBuilder().WithId(LucyId).WithName("Lucia Ferrante").WithEmail("lucia.ferrante@example.org").Inactive().Build();

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task List_passes_the_query_to_the_repository_and_returns_its_page()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var query = new UserQuery("okoro", Role.Member, Active: true, PageNumber: 1, PageSize: 10);

        var result = await harness.UserService().ListAsync(ServiceHarness.Admin, query, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(query, harness.Users.LastQuery);
        Assert.Equal([InesId], result.Value.Items.Select(user => user.Id).ToList());
        Assert.Equal(1, result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task List_of_inactive_users_returns_the_deactivated_user_whose_history_stays()
    {
        var harness = ServiceHarness.WithUsers(Ines(), FormerMember());
        var query = new UserQuery(null, null, Active: false, PageNumber: 1, PageSize: 25);

        var result = await harness.UserService().ListAsync(ServiceHarness.Admin, query, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Contains(result.Value.Items, user => user.Id == LucyId && !user.IsActive);
        Assert.DoesNotContain(result.Value.Items, user => user.Id == InesId);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Get_returns_the_user()
    {
        var harness = ServiceHarness.WithUsers(Ines());

        var result = await harness.UserService().GetAsync(ServiceHarness.Admin, InesId, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("Ines Okoro", result.Value.Name);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Get_of_an_unknown_user_is_not_found_with_USER_1()
    {
        var harness = ServiceHarness.WithUsers(Ines());

        var result = await harness.UserService().GetAsync(ServiceHarness.Admin, UnknownId, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("USER-1", violation.RuleId);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_can_still_read_a_user()
    {
        var harness = ServiceHarness.WithUsers(Ines());

        var result = await harness.UserService().GetAsync(ServiceHarness.DeactivatedAdmin, InesId, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(InesId, result.Value.Id);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Reads_write_no_audit_entry_and_never_save()
    {
        var harness = ServiceHarness.WithUsers(Ines());
        var service = harness.UserService();

        var got = await service.GetAsync(ServiceHarness.Admin, InesId, TestContext.Current.CancellationToken);
        var listed = await service.ListAsync(ServiceHarness.Admin, new UserQuery(null, null, null, 1, 25), TestContext.Current.CancellationToken);

        Assert.True(got.IsSuccess);
        Assert.True(listed.IsSuccess);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }
}
