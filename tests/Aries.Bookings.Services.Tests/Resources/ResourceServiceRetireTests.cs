using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Resources;

/// <summary>RES-2 retirement (<c>POST /api/resources/{id}/retirement</c>) and its reads; AUDIT-1 records the reason.</summary>
public sealed class ResourceServiceRetireTests
{
    private static readonly Guid LarchId = new("0193b2c0-0000-7000-8000-000000000631");
    private static readonly Guid UnknownId = new("0193b2c0-0000-7000-8000-000000000639");
    private static readonly DateTimeOffset EarlierRetirement = new(2026, 11, 2, 12, 0, 0, TimeSpan.Zero);

    private static Resource Larch() => new ResourceBuilder().WithId(LarchId).WithName("Larch").Build();

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_marks_the_resource_retired_at_now_and_keeps_it()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().RetireAsync(ServiceHarness.Admin, LarchId, "Floor closing", TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(LarchId, result.Value.Resource.Id);
        var stored = Assert.Single(harness.Resources.Committed, resource => resource.Id == LarchId);
        Assert.True(stored.IsRetired);
        Assert.Equal(TestClock.Now, stored.RetiredAt);
        Assert.Equal("Larch", stored.Name);
        Assert.Equal(6, stored.Seats);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retiring_a_retired_resource_is_a_RES_2_conflict_and_keeps_the_first_retirement()
    {
        var retired = new ResourceBuilder().WithId(LarchId).WithName("Larch").Retired(EarlierRetirement).Build();
        var harness = ServiceHarness.WithResources(retired);

        var result = await harness.ResourceService().RetireAsync(ServiceHarness.Admin, LarchId, "Floor closing", TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-2", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(EarlierRetirement, Assert.Single(harness.Resources.Committed).RetiredAt);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retiring_an_unknown_resource_is_not_found()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().RetireAsync(ServiceHarness.Admin, UnknownId, "Floor closing", TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("RES-2", violation.RuleId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_records_one_resource_retired_entry_with_the_reason_in_the_same_save()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().RetireAsync(ServiceHarness.Admin, LarchId, "Floor closing", TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("resource.retired", entry.Action);
        Assert.Equal("Resource", entry.EntityType);
        Assert.Equal(LarchId, entry.EntityId);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(Channel.Ui, entry.Channel);
        Assert.Equal("Floor closing", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_retiring_a_resource_is_forbidden_with_USER_3_and_saves_nothing()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().RetireAsync(ServiceHarness.DeactivatedAdmin, LarchId, "Floor closing", TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.False(Assert.Single(harness.Resources.Committed).IsRetired);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Get_of_a_retired_resource_returns_it_marked_retired_because_history_stays()
    {
        var retired = new ResourceBuilder().WithId(LarchId).WithName("Larch").Retired(EarlierRetirement).Build();
        var harness = ServiceHarness.WithResources(retired);

        var result = await harness.ResourceService().GetAsync(ServiceHarness.Admin, LarchId, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsRetired);
        Assert.Equal(EarlierRetirement, result.Value.RetiredAt);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Get_of_an_unknown_resource_is_not_found_with_RES_1()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().GetAsync(ServiceHarness.Admin, UnknownId, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("RES-1", violation.RuleId);
    }
}
