using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// <c>GET /api/resources/{id}</c> (Any) and <c>PUT /api/resources/{id}</c> (Admin; api-contract C8.3): RES-2's edit of
/// the fields admin-resource's form shows (name, location, description, seats, features or plate; the type is set on
/// create), held to RES-1. One <c>resource.updated</c> AUDIT-1 entry per edit, none when refused.
/// </summary>
public sealed class UpdateResourceEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid UnknownId = new("0193b2c3-0000-7000-8000-000000002299");

    private static object Body(TestResource resource) => new
    {
        name = resource.Name,
        location = resource.Location,
        description = resource.Description,
        seats = resource.Seats,
        features = resource.Features,
        plate = resource.Plate,
    };

    private async Task<TestResource> InsertAsync(TestResourceBuilder builder, int n)
    {
        var resource = builder.WithId(new Guid($"0193b2c3-0000-7000-8000-0000000022{n:d2}")).Build();
        await factory.InsertResourceAsync(resource, TestContext.Current.CancellationToken);
        return resource;
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Member_reads_a_room_by_id()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Linden").WithSeats(12).WithFeatures("Screen", "VideoConference", "Whiteboard"), 1);
        var member = await factory.SharedMemberAsync();

        await ReadBack.AssertResourceAsync(member.Client, room, ct);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Admin_reads_a_retired_resource_marked_retired_because_its_history_stays()
    {
        var ct = TestContext.Current.CancellationToken;
        var retired = await InsertAsync(new TestResourceBuilder().WithName("Old Annexe").Retired(TestClock.Now.AddDays(-10)), 2);
        var admin = await factory.SharedAdminAsync();

        await ReadBack.AssertResourceAsync(admin.Client, retired, ct);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Unknown_resource_id_is_404_naming_RES_1()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync($"/api/resources/{UnknownId}", ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "RES-1", ct);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Admin_edits_a_rooms_fields_200_and_reads_them_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Elm"), 3);
        var admin = await factory.SharedAdminAsync();
        var edited = room with
        {
            Name = "Elm East",
            Location = "Test floor 4",
            Description = "Refitted corner room",
            Seats = 10,
            Features = ["Screen", "VideoConference", "Whiteboard"],
        };

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{room.Id}", Body(edited), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        ReadBack.AssertResource(await Json.ReadAsync(response, ct), edited);
        await ReadBack.AssertResourceAsync(admin.Client, edited, ct);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Admin_edits_a_cars_plate_200_and_reads_it_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var car = await InsertAsync(new TestResourceBuilder().WithName("Test Car 7").AsCar("TE57 OLD", 4), 4);
        var admin = await factory.SharedAdminAsync();
        var edited = car with { Plate = "TE57 NEW" };

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{car.Id}", Body(edited), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await ReadBack.AssertResourceAsync(admin.Client, edited, ct);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Keeping_the_rooms_own_name_in_another_case_is_200()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Ash"), 5);
        var admin = await factory.SharedAdminAsync();
        var edited = room with { Name = "ASH" };

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{room.Id}", Body(edited), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await ReadBack.AssertResourceAsync(admin.Client, edited, ct);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Name_of_another_room_is_409_RES_1_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Beech"), 6);
        await InsertAsync(new TestResourceBuilder().WithName("Cherry"), 7);
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{room.Id}", Body(room with { Name = "cherry" }), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-1", ct);
        Assert.Contains("cherry", Json.String(problem, "detail"), StringComparison.OrdinalIgnoreCase);
        Problem.AssertWords(problem, SignedWords.NameAlreadyUsedTitle, SignedWords.NameAlreadyUsed("cherry"));
        await ReadBack.AssertResourceAsync(admin.Client, room, ct);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Giving_a_room_a_plate_is_422_RES_1_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Fir"), 8);
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{room.Id}", Body(room with { Plate = "TE26 RMX" }), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-1", ct);
        Assert.Equal(["RES-1"], Json.Array(problem, "violations").Select(violation => Json.String(violation, "ruleId")));
        Problem.AssertWords(problem, SignedWords.RuleNotMet, SignedWords.HasNoPlate("Room", "TE26 RMX"));
        Assert.Equal([SignedWords.HasNoPlate("Room", "TE26 RMX")], Problem.ViolationDetails(problem));
        await ReadBack.AssertResourceAsync(admin.Client, room, ct);
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Editing_an_unknown_resource_is_404_naming_RES_1()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var ghost = new TestResourceBuilder().WithId(UnknownId).WithName("Ghost").Build();

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{UnknownId}", Body(ghost), ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "RES-1", ct);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Edit_records_one_resource_updated_entry_with_the_location_before_and_after()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Holly"), 9);
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{room.Id}", Body(room with { Location = "Test floor 6" }), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entry = await AuditRows.AssertSingleAsync(factory, room.Id, "resource.updated", "Resource", admin.User.Id, "Api", ct);
        Assert.Equal(room.Id, entry.ResourceId);
        Assert.Equal("Test floor 2", entry.Before("location"));
        Assert.Equal("Test floor 6", entry.After("location"));
        Assert.False(entry.Records("name"), "An unchanged field is not recorded as a change.");
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "RES-1")]
    public async Task Refused_edit_leaves_no_activity_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Yew"), 10);
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{room.Id}", Body(room with { Plate = "TE26 YEW" }), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-1", ct);
        Problem.AssertWords(problem, SignedWords.RuleNotMet, SignedWords.HasNoPlate("Room", "TE26 YEW"));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_editing_a_resource_is_403_USER_2_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(new TestResourceBuilder().WithName("Oak"), 11);
        var member = await factory.SharedMemberAsync();

        var response = await Http.PutAsync(member.Client, $"/api/resources/{room.Id}", Body(room with { Seats = 40 }), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
        await ReadBack.AssertResourceAsync(member.Client, room, ct);
    }
}
