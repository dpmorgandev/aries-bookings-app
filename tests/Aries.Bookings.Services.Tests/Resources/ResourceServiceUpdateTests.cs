using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Resources;

/// <summary>RES-2's edit (<c>PUT /api/resources/{id}</c>), held to RES-1, with its AUDIT-1 entry in the same save.</summary>
public sealed class ResourceServiceUpdateTests
{
    private static readonly Guid LarchId = new("0193b2c0-0000-7000-8000-000000000621");
    private static readonly Guid RowanId = new("0193b2c0-0000-7000-8000-000000000622");
    private static readonly Guid CarId = new("0193b2c0-0000-7000-8000-000000000623");
    private static readonly Guid UnknownId = new("0193b2c0-0000-7000-8000-000000000629");

    private static Resource Larch() => new ResourceBuilder().WithId(LarchId).WithName("Larch").Build();

    private static Resource Rowan() => new ResourceBuilder().WithId(RowanId).WithName("Rowan").Build();

    private static ResourceDetails LarchEdited() => new(
        "Larch", "Test floor 4", "Corner room, refitted", 10,
        new HashSet<RoomFeature> { RoomFeature.Screen, RoomFeature.VideoConference, RoomFeature.Whiteboard }, null);

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Admin_edits_a_rooms_location_description_seats_and_features()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().UpdateAsync(ServiceHarness.Admin, LarchId, LarchEdited(), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Resources.Committed, resource => resource.Id == LarchId);
        Assert.Equal("Room", stored.TypeCode);
        Assert.Equal("Test floor 4", stored.Location);
        Assert.Equal("Corner room, refitted", stored.Description);
        Assert.Equal(10, stored.Seats);
        Assert.Equal([RoomFeature.Screen, RoomFeature.VideoConference, RoomFeature.Whiteboard], stored.Features.Order());
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Admin_edits_a_cars_plate()
    {
        var car = new ResourceBuilder().WithId(CarId).WithName("Test Car 9").AsCar("TE57 CAR").Build();
        var harness = ServiceHarness.WithResources(car);
        var details = new ResourceDetails("Test Car 9", "Test floor 2", "Corner room by the lifts", 4, new HashSet<RoomFeature>(), "TE57 NEW");

        var result = await harness.ResourceService().UpdateAsync(ServiceHarness.Admin, CarId, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("TE57 NEW", Assert.Single(harness.Resources.Committed, resource => resource.Id == CarId).Plate);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Keeping_the_rooms_own_name_in_another_case_is_allowed()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().UpdateAsync(
            ServiceHarness.Admin, LarchId, LarchEdited() with { Name = "LARCH" }, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal("LARCH", result.Value.Name);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Name_of_another_room_is_a_RES_1_conflict_and_saves_nothing()
    {
        var harness = ServiceHarness.WithResources(Larch(), Rowan());

        var result = await harness.ResourceService().UpdateAsync(
            ServiceHarness.Admin, LarchId, LarchEdited() with { Name = "rowan" }, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Contains("rowan", violation.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Giving_a_room_a_plate_is_a_RES_1_business_rule_violation_and_saves_nothing()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().UpdateAsync(
            ServiceHarness.Admin, LarchId, LarchEdited() with { Plate = "TE26 RMX" }, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-1", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Editing_an_unknown_resource_is_not_found()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().UpdateAsync(ServiceHarness.Admin, UnknownId, LarchEdited(), TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("RES-1", violation.RuleId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Edit_records_one_resource_updated_entry_with_each_changed_field_before_and_after()
    {
        var harness = ServiceHarness.WithResources(Larch());
        var details = new ResourceDetails(
            "Larch", "Test floor 4", "Corner room by the lifts", 6,
            new HashSet<RoomFeature> { RoomFeature.Screen, RoomFeature.Whiteboard }, null);

        var result = await harness.ResourceService().UpdateAsync(ServiceHarness.Admin, LarchId, details, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("resource.updated", entry.Action);
        Assert.Equal("Resource", entry.EntityType);
        Assert.Equal(LarchId, entry.EntityId);
        Assert.Equal(LarchId, entry.ResourceId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(Channel.Ui, entry.Channel);
        Assert.Equal([new FieldChange("location", "Test floor 2", "Test floor 4")], entry.Changes);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_editing_a_resource_is_forbidden_with_USER_3_and_saves_nothing()
    {
        var harness = ServiceHarness.WithResources(Larch());

        var result = await harness.ResourceService().UpdateAsync(ServiceHarness.DeactivatedAdmin, LarchId, LarchEdited(), TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }
}
