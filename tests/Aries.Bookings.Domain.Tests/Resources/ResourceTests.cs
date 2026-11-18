using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Tests.Builders;

namespace Aries.Bookings.Domain.Tests.Resources;

/// <summary>
/// RES-1 (type-specific attributes, data-model C2; the name is unique per type by its key) and RES-2 (edit, retire,
/// never delete) at their edges. Each row is its own test.
/// </summary>
public sealed class ResourceTests
{
    private static readonly Guid NewId = new("0193b2c0-0000-7000-8000-000000000071");
    private static readonly IReadOnlySet<RoomFeature> NoFeatures = new HashSet<RoomFeature>();
    private static readonly IReadOnlySet<RoomFeature> ScreenAndVc = new HashSet<RoomFeature> { RoomFeature.Screen, RoomFeature.VideoConference };

    private static Result<Resource> CreateRoom(int? seats = 8, IReadOnlySet<RoomFeature>? features = null, string? plate = null) =>
        Resource.Create(NewId, ResourceTypes.Room, "Juniper", "Test floor 3", "Quiet room by the stairs", seats, features ?? ScreenAndVc, plate);

    private static Result<Resource> CreateCar(int? seats = 5, IReadOnlySet<RoomFeature>? features = null, string? plate = "TE26 EST") =>
        Resource.Create(NewId, ResourceTypes.Car, "Test Estate 4", "Test car park", "Hybrid estate", seats, features ?? NoFeatures, plate);

    private static void AssertOnlyRes1BusinessRules(Result<Resource> result, int count)
    {
        Assert.False(result.IsSuccess);
        Assert.Equal(count, result.Violations.Count);
        Assert.All(result.Violations, violation =>
        {
            Assert.Equal("RES-1", violation.RuleId);
            Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
            Assert.False(string.IsNullOrWhiteSpace(violation.Message));
        });
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Room_with_seats_and_features_is_created_active_with_every_field()
    {
        var result = CreateRoom();

        Assert.True(result.IsSuccess);
        Assert.Equal(NewId, result.Value.Id);
        Assert.Equal("Room", result.Value.TypeCode);
        Assert.Equal("Juniper", result.Value.Name);
        Assert.Equal("Test floor 3", result.Value.Location);
        Assert.Equal("Quiet room by the stairs", result.Value.Description);
        Assert.Equal(8, result.Value.Seats);
        Assert.Equal([RoomFeature.Screen, RoomFeature.VideoConference], result.Value.Features.Order());
        Assert.Null(result.Value.Plate);
        Assert.False(result.Value.IsRetired);
        Assert.Null(result.Value.RetiredAt);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Room_with_no_features_is_created()
    {
        var result = CreateRoom(features: NoFeatures);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Features);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Room_with_1_seat_is_created()
    {
        var result = CreateRoom(seats: 1);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Seats);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Room_with_0_seats_is_a_RES_1_violation()
    {
        AssertOnlyRes1BusinessRules(CreateRoom(seats: 0), 1);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Room_without_seats_is_a_RES_1_violation()
    {
        AssertOnlyRes1BusinessRules(CreateRoom(seats: null), 1);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Room_with_a_plate_is_a_RES_1_violation_naming_the_plate()
    {
        var result = CreateRoom(plate: "TE26 RMX");

        AssertOnlyRes1BusinessRules(result, 1);
        Assert.Contains("plate", result.Violations[0].Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Car_with_seats_and_a_plate_is_created_with_no_features()
    {
        var result = CreateCar();

        Assert.True(result.IsSuccess);
        Assert.Equal("Car", result.Value.TypeCode);
        Assert.Equal(5, result.Value.Seats);
        Assert.Equal("TE26 EST", result.Value.Plate);
        Assert.Empty(result.Value.Features);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Car_with_a_feature_is_a_RES_1_violation_naming_the_features()
    {
        var result = CreateCar(features: new HashSet<RoomFeature> { RoomFeature.Screen });

        AssertOnlyRes1BusinessRules(result, 1);
        Assert.Contains("feature", result.Violations[0].Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Car_without_a_plate_is_a_RES_1_violation()
    {
        AssertOnlyRes1BusinessRules(CreateCar(plate: null), 1);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Car_without_seats_is_a_RES_1_violation()
    {
        AssertOnlyRes1BusinessRules(CreateCar(seats: null), 1);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Car_with_a_feature_and_without_a_plate_returns_both_RES_1_violations()
    {
        AssertOnlyRes1BusinessRules(CreateCar(features: new HashSet<RoomFeature> { RoomFeature.Whiteboard }, plate: null), 2);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Names_differing_only_in_case_and_surrounding_spaces_have_the_same_key()
    {
        Assert.Equal(Resource.NormaliseName("Larch"), Resource.NormaliseName("  LARCH "));
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Name_key_is_the_name_trimmed_and_lower_cased()
    {
        Assert.Equal("board room", Resource.NormaliseName(" Board Room "));
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Names_differing_by_one_character_have_different_keys()
    {
        Assert.NotEqual(Resource.NormaliseName("Larch"), Resource.NormaliseName("Larch 2"));
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public void Edit_replaces_the_editable_fields_and_keeps_id_and_type()
    {
        var room = new ResourceBuilder().WithId(NewId).Build();

        var result = room.Update(ResourceTypes.Room, "Larch East", "Test floor 4", "Refitted corner room", 10, ScreenAndVc, null);

        Assert.True(result.IsSuccess);
        Assert.Equal(NewId, result.Value.Id);
        Assert.Equal("Room", result.Value.TypeCode);
        Assert.Equal("Larch East", result.Value.Name);
        Assert.Equal("Test floor 4", result.Value.Location);
        Assert.Equal("Refitted corner room", result.Value.Description);
        Assert.Equal(10, result.Value.Seats);
        Assert.Equal([RoomFeature.Screen, RoomFeature.VideoConference], result.Value.Features.Order());
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Edit_giving_a_room_a_plate_is_a_RES_1_violation()
    {
        var room = new ResourceBuilder().Build();

        AssertOnlyRes1BusinessRules(room.Update(ResourceTypes.Room, "Larch", "Test floor 2", "Corner room by the lifts", 6, ScreenAndVc, "TE26 RMX"), 1);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public void Edit_clearing_a_cars_plate_is_a_RES_1_violation()
    {
        var car = new ResourceBuilder().AsCar("TE57 CAR").Build();

        AssertOnlyRes1BusinessRules(car.Update(ResourceTypes.Car, "Larch", "Test floor 2", "Corner room by the lifts", 4, NoFeatures, null), 1);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public void Retiring_an_active_resource_marks_it_retired_at_now()
    {
        var room = new ResourceBuilder().Build();

        var result = room.Retire(TestClock.Now);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsRetired);
        Assert.Equal(TestClock.Now, result.Value.RetiredAt);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public void Retirement_keeps_every_other_field_so_history_stays()
    {
        var room = new ResourceBuilder().WithId(NewId).WithName("Larch").Build();

        var result = room.Retire(TestClock.Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(NewId, result.Value.Id);
        Assert.Equal("Larch", result.Value.Name);
        Assert.Equal("Room", result.Value.TypeCode);
        Assert.Equal(6, result.Value.Seats);
        Assert.Equal([RoomFeature.Screen, RoomFeature.Whiteboard], result.Value.Features.Order());
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public void Retiring_a_retired_resource_is_a_RES_2_conflict_naming_it()
    {
        var room = new ResourceBuilder().WithName("Larch").Retired(TestClock.Now.AddDays(-3)).Build();

        var result = room.Retire(TestClock.Now);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("RES-2", violation.RuleId);
        Assert.Equal(ViolationKind.Conflict, violation.Kind);
        Assert.Contains("Larch", violation.Message, StringComparison.Ordinal);
    }
}
