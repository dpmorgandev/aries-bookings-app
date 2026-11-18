using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// <c>POST /api/resources</c> (api-contract C8.3, C9): Admin only; 201 <c>Resource</c> with <c>Location</c>; 409 RES-1
/// for a name already used by that type, in any case; 422 RES-1 for an attribute the type doesn't have or a missing
/// one (data-model C2), every violation listed. One <c>resource.created</c> AUDIT-1 entry, none when refused.
/// </summary>
public sealed class CreateResourceEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static object RoomBody(string name, int? seats = 8, string[]? features = null, string? plate = null) => new
    {
        name,
        type = "Room",
        location = "Test floor 3",
        description = "Quiet room by the stairs",
        seats,
        features = features ?? ["Screen", "VideoConference"],
        plate,
    };

    private static object CarBody(string name, string? plate = "TE26 EST", string[]? features = null) => new
    {
        name,
        type = "Car",
        location = "Test car park",
        description = "Hybrid estate",
        seats = 5,
        features = features ?? [],
        plate,
    };

    private async Task<TestResource> InsertRoomAsync(int n, string name)
    {
        var room = new TestResourceBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000021{n:d2}")).WithName(name).Build();
        await factory.InsertResourceAsync(room, TestContext.Current.CancellationToken);
        return room;
    }

    private static IReadOnlyList<string?> ViolationRuleIds(System.Text.Json.JsonElement problem) =>
        [.. Json.Array(problem, "violations").Select(violation => Json.String(violation, "ruleId"))];

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Admin_creates_a_room_with_seats_and_features_201_with_Location_and_reads_it_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Juniper"), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        var id = Json.Property(body, "id").GetGuid();
        var expected = new TestResource(id, "Room", "Juniper", "Test floor 3", "Quiet room by the stairs", 8, ["Screen", "VideoConference"], null, false, null);
        ReadBack.AssertResource(body, expected);
        Assert.Equal($"/api/resources/{id}", Http.LocationPath(response));
        await ReadBack.AssertResourceAsync(admin.Client, expected, ct);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Admin_creates_a_car_with_seats_and_a_plate_201_and_reads_it_back_with_null_features()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", CarBody("Test Estate 4"), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, ct), "id").GetGuid();
        var expected = new TestResource(id, "Car", "Test Estate 4", "Test car park", "Hybrid estate", 5, [], "TE26 EST", false, null);
        await ReadBack.AssertResourceAsync(admin.Client, expected, ct);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Room_name_already_used_in_another_case_is_409_RES_1_naming_it()
    {
        var ct = TestContext.Current.CancellationToken;
        await InsertRoomAsync(1, "Larch");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody(" LARCH "), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-1", ct);
        Assert.Contains("larch", Json.String(problem, "detail"), StringComparison.OrdinalIgnoreCase);
        Problem.AssertWords(problem, SignedWords.NameAlreadyUsedTitle, SignedWords.NameAlreadyUsed(" LARCH "));
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Room", "Larch", ct));
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Car_named_like_an_existing_room_is_201_because_names_are_unique_per_type()
    {
        var ct = TestContext.Current.CancellationToken;
        await InsertRoomAsync(2, "Rowan");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", CarBody("Rowan", "TE26 ROW"), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Car", "Rowan", ct));
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Room", "Rowan", ct));
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Room_with_a_plate_is_422_RES_1_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Spruce", plate: "TE26 RMX"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-1", ct);
        Assert.Equal(["RES-1"], ViolationRuleIds(problem));
        Problem.AssertWords(problem, SignedWords.RuleNotMet, SignedWords.HasNoPlate("Room", "TE26 RMX"));
        Assert.Equal([SignedWords.HasNoPlate("Room", "TE26 RMX")], Problem.ViolationDetails(problem));
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Room", "Spruce", ct));
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Car_with_a_feature_and_no_plate_is_422_listing_both_RES_1_violations()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", CarBody("Test Van 8", plate: null, features: ["Whiteboard"]), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-1", ct);
        Assert.Equal(["RES-1", "RES-1"], ViolationRuleIds(problem));
        Assert.Equal("2 rules failed.", Json.String(problem, "detail"));
        Problem.AssertWords(problem, SignedWords.RuleNotMet, "2 rules failed.");
        Assert.Equal(
            [SignedWords.HasNoFeatures("Car", "Whiteboard"), SignedWords.NeedsAPlate("Car")],
            Problem.ViolationDetails(problem));
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Car", "Test Van 8", ct));
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Create_records_one_resource_created_entry_naming_the_resource()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Hazel", seats: 4), ct, fromWebApp: true);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, ct), "id").GetGuid();
        var entry = await AuditRows.AssertSingleAsync(factory, id, "resource.created", "Resource", admin.User.Id, "Ui", ct);
        Assert.Equal(id, entry.ResourceId);
        Assert.Null(entry.Before("name"));
        Assert.Equal("Hazel", entry.After("name"));
        Assert.Null(entry.Reason);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "RES-1")]
    public async Task Refused_create_leaves_no_activity_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        await InsertRoomAsync(3, "Maple");
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("maple"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-1", ct);
        Problem.AssertWords(problem, SignedWords.NameAlreadyUsedTitle, SignedWords.NameAlreadyUsed("maple"));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_creating_a_resource_is_403_USER_2_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await Http.PostAsync(member.Client, "/api/resources", RoomBody("Willow"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Room", "Willow", ct));
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Type_Catering_is_400_naming_type_because_it_is_not_a_bookable_type()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new { name = "Lunch trolley", type = "Catering", location = "Test kitchen", description = "Trolley", seats = (int?)null, features = Array.Empty<string>(), plate = (string?)null };

        var response = await Http.PostAsync(admin.Client, "/api/resources", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "type"), $"Expected an error naming type: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Unknown_feature_is_400_naming_features()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBody("Poplar", features: ["Projector"]), ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "features"), $"Expected an error naming features: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Create_without_a_name_is_400_naming_name()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new { type = "Room", location = "Test floor 3", description = "No name", seats = 4, features = Array.Empty<string>(), plate = (string?)null };

        var response = await Http.PostAsync(admin.Client, "/api/resources", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "name"), $"Expected an error naming name: {errors}");
    }
}
