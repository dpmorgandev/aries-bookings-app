using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
using static Aries.Bookings.Services.Tests.Constraints.ConstraintWorld;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// RES-4's menu (api-contract C8.3): admins create, update and retire items, one <c>catering_item.*</c> entry each in
/// the same save (AUDIT-1); members see active items only.
/// </summary>
public sealed class CateringServiceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task An_admin_lists_every_item_retired_ones_included()
    {
        var harness = Harness();

        var result = await harness.CateringService().ListItemsAsync(ServiceHarness.Admin, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([SandwichesId, RetiredItemId], result.Value.Select(item => item.Id));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task A_Member_lists_the_active_items_only()
    {
        var harness = Harness();

        var result = await harness.CateringService().ListItemsAsync(BookingPeople.Member, Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal([SandwichesId], result.Value.Select(item => item.Id));
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_adds_an_item_with_one_catering_item_created_entry_in_the_same_save()
    {
        var harness = Harness();

        var result = await harness.CateringService().CreateItemAsync(
            ServiceHarness.Admin, new CateringItemDetails("Cheese board", "Three cheeses with crackers"), Ct);

        Assert.True(result.IsSuccess);
        var created = Assert.Single(harness.CateringItems.Committed, item => item.Name == "Cheese board");
        Assert.Equal("Three cheeses with crackers", created.Description);
        Assert.False(created.IsRetired);
        ServiceHarness.AssertVersion7From(TestClock.Now, created.Id);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("catering_item.created", entry.Action);
        Assert.Equal("CateringItem", entry.EntityType);
        Assert.Equal(created.Id, entry.EntityId);
        Assert.Equal(Channel.Ui, entry.Channel);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_renames_an_item_with_one_catering_item_updated_entry()
    {
        var harness = Harness();

        var result = await harness.CateringService().UpdateItemAsync(
            ServiceHarness.Admin, SandwichesId, new CateringItemDetails("Deli sandwiches", "Mixed deli sandwiches"), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal("Deli sandwiches", Assert.Single(harness.CateringItems.Committed, item => item.Id == SandwichesId).Name);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("catering_item.updated", entry.Action);
        var name = Assert.Single(entry.Changes, change => change.Field == "name");
        Assert.Equal("Club sandwiches", name.Before);
        Assert.Equal("Deli sandwiches", name.After);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_retires_an_item_with_one_catering_item_retired_entry_carrying_the_reason()
    {
        var harness = Harness();

        var result = await harness.CateringService().RetireItemAsync(ServiceHarness.Admin, SandwichesId, "Supplier stopped making them", Ct);

        Assert.True(result.IsSuccess);
        Assert.True(Assert.Single(harness.CateringItems.Committed, item => item.Id == SandwichesId).IsRetired);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("catering_item.retired", entry.Action);
        Assert.Equal("Supplier stopped making them", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_retires_an_item_without_a_reason_and_its_entry_has_no_reason()
    {
        var harness = Harness();

        var result = await harness.CateringService().RetireItemAsync(ServiceHarness.Admin, SandwichesId, null, Ct);

        Assert.True(result.IsSuccess);
        Assert.True(Assert.Single(harness.CateringItems.Committed, item => item.Id == SandwichesId).IsRetired);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("catering_item.retired", entry.Action);
        Assert.Null(entry.Reason);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task Retiring_a_retired_item_is_a_RES_4_conflict_and_nothing_is_written()
    {
        var harness = Harness();

        var result = await harness.CateringService().RetireItemAsync(ServiceHarness.Admin, RetiredItemId, "Again", Ct);

        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-4", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    public async Task Updating_an_unknown_item_is_not_found()
    {
        var harness = Harness();

        var result = await harness.CateringService().UpdateItemAsync(ServiceHarness.Admin, UnknownId, new CateringItemDetails("Any", "Any"), Ct);

        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
    }

    [Fact]
    [Trait("Rule", "RES-4")]
    [Trait("Rule", "USER-3")]
    public async Task A_deactivated_admin_cannot_add_an_item()
    {
        var harness = Harness();

        var result = await harness.CateringService().CreateItemAsync(ServiceHarness.DeactivatedAdmin, new CateringItemDetails("Cheese board", "Cheeses"), Ct);

        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Equal(2, harness.CateringItems.Committed.Count);
    }
}
