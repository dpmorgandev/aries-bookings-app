using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Resources;

/// <summary>RES-1 create (<c>POST /api/resources</c>), with its AUDIT-1 entry in the same save.</summary>
public sealed class ResourceServiceCreateTests
{
    private static readonly Guid ExistingRoomId = new("0193b2c0-0000-7000-8000-000000000611");

    private static readonly ResourceDetails Juniper = new(
        "Juniper", "Test floor 3", "Quiet room by the stairs", 8,
        new HashSet<RoomFeature> { RoomFeature.Screen, RoomFeature.VideoConference }, null);

    private static readonly ResourceDetails EstateCar = new(
        "Test Estate 4", "Test car park", "Hybrid estate", 5, new HashSet<RoomFeature>(), "TE26 EST");

    private static Resource ExistingLarch() => new ResourceBuilder().WithId(ExistingRoomId).WithName("Larch").Build();

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Admin_creates_a_room_with_its_seats_and_features()
    {
        var harness = ServiceHarness.WithResources();

        var result = await harness.ResourceService().CreateAsync(ServiceHarness.Admin, "Room", Juniper, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Resources.Committed, resource => resource.Id == result.Value.Id);
        Assert.Equal("Room", stored.TypeCode);
        Assert.Equal("Juniper", stored.Name);
        Assert.Equal("Test floor 3", stored.Location);
        Assert.Equal("Quiet room by the stairs", stored.Description);
        Assert.Equal(8, stored.Seats);
        Assert.Equal([RoomFeature.Screen, RoomFeature.VideoConference], stored.Features.Order());
        Assert.Null(stored.Plate);
        Assert.False(stored.IsRetired);
        ServiceHarness.AssertVersion7From(TestClock.Now, stored.Id);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Admin_creates_a_car_with_its_seats_and_plate()
    {
        var harness = ServiceHarness.WithResources();

        var result = await harness.ResourceService().CreateAsync(ServiceHarness.Admin, "Car", EstateCar, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(harness.Resources.Committed, resource => resource.Id == result.Value.Id);
        Assert.Equal("Car", stored.TypeCode);
        Assert.Equal(5, stored.Seats);
        Assert.Equal("TE26 EST", stored.Plate);
        Assert.Empty(stored.Features);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Room_name_already_used_in_another_case_is_a_RES_1_conflict_naming_it_and_saves_nothing()
    {
        var harness = ServiceHarness.WithResources(ExistingLarch());

        var result = await harness.ResourceService().CreateAsync(
            ServiceHarness.Admin, "Room", Juniper with { Name = " LARCH " }, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Contains("Larch", violation.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Car_with_the_name_of_an_existing_room_is_allowed_because_names_are_unique_per_type()
    {
        var harness = ServiceHarness.WithResources(ExistingLarch());

        var result = await harness.ResourceService().CreateAsync(
            ServiceHarness.Admin, "Car", EstateCar with { Name = "Larch" }, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, harness.Resources.Committed.Count(resource => resource.Name == "Larch"));
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Room_with_a_plate_is_a_RES_1_business_rule_violation_and_saves_nothing()
    {
        var harness = ServiceHarness.WithResources();

        var result = await harness.ResourceService().CreateAsync(
            ServiceHarness.Admin, "Room", Juniper with { Plate = "TE26 RMX" }, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-1", violation.RuleId);
        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Duplicate_name_with_a_bad_attribute_returns_only_the_409_conflict_before_the_422_rules()
    {
        var harness = ServiceHarness.WithResources(ExistingLarch());

        var result = await harness.ResourceService().CreateAsync(
            ServiceHarness.Admin, "Room", Juniper with { Name = "Larch", Plate = "TE26 RMX" }, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Create_records_one_resource_created_entry_naming_the_resource_in_the_same_save()
    {
        var harness = ServiceHarness.WithResources();

        var result = await harness.ResourceService().CreateAsync(ServiceHarness.Admin, "Room", Juniper, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("resource.created", entry.Action);
        Assert.Equal("Resource", entry.EntityType);
        Assert.Equal(result.Value.Id, entry.EntityId);
        Assert.Equal(result.Value.Id, entry.ResourceId);
        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(Channel.Ui, entry.Channel);
        Assert.Contains(new FieldChange("name", null, "Juniper"), entry.Changes);
        Assert.Null(entry.Reason);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Save_refused_by_the_unique_name_index_is_a_RES_1_conflict_and_commits_no_entry()
    {
        var harness = ServiceHarness.WithResources();
        harness.UnitOfWork.FailSaveWith = new PersistenceConflictException(ConflictReason.DuplicateName);

        var result = await harness.ResourceService().CreateAsync(ServiceHarness.Admin, "Room", Juniper, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-1", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Empty(harness.Resources.Committed);
        Assert.Empty(harness.AuditLog.Committed);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_creating_a_resource_is_forbidden_with_USER_3_and_saves_nothing()
    {
        var harness = ServiceHarness.WithResources();

        var result = await harness.ResourceService().CreateAsync(ServiceHarness.DeactivatedAdmin, "Room", Juniper, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-3", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.Empty(harness.Resources.Committed);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
    }
}
