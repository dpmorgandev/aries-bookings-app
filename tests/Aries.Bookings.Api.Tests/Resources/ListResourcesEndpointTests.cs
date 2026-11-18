using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// <c>GET /api/resources</c> (api-contract C8.3): any signed-in user; members never see retired resources. Each test
/// inserts its own rows and asserts only on them, so the shared class database doesn't couple the tests.
/// </summary>
public sealed class ListResourcesEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateTimeOffset RetiredAt = TestClock.Now.AddDays(-10);

    private async Task<IReadOnlyList<JsonElement>> ListAsync(HttpClient client, string query, CancellationToken ct)
    {
        var response = await client.GetAsync("/api/resources" + query, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return Json.Array(await Json.ReadAsync(response, ct), "items");
    }

    private static bool Lists(IReadOnlyList<JsonElement> items, Guid id) =>
        items.Any(item => Json.Property(item, "id").GetGuid() == id);

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Resources_without_a_token_are_401_naming_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/api/resources", ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_lists_active_rooms_and_cars_with_their_fields_on_a_first_page_of_25()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000901"))
            .WithName("Larch").WithLocation("Test floor 2").WithDescription("Corner room by the lifts")
            .WithSeats(6).WithFeatures("Screen", "Whiteboard").Build();
        var car = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000902"))
            .WithName("Test Car 9").WithLocation("Test car park").WithDescription("Hybrid estate")
            .AsCar("TE57 CAR", 4).Build();
        await factory.InsertResourceAsync(room, ct);
        await factory.InsertResourceAsync(car, ct);
        var member = await factory.SignInAs(Role.Member);

        var response = await member.Client.GetAsync("/api/resources", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await Json.ReadAsync(response, ct);
        Assert.Equal(1, Json.Property(page, "page").GetInt32());
        Assert.Equal(25, Json.Property(page, "pageSize").GetInt32());
        var items = Json.Array(page, "items");
        Assert.Equal(items.Count, Json.Property(page, "totalCount").GetInt32());
        ReadBack.AssertListed(items, room);
        ReadBack.AssertListed(items, car);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_never_sees_a_retired_resource()
    {
        var ct = TestContext.Current.CancellationToken;
        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000911"))
            .WithName("Old Annexe").Retired(RetiredAt).Build();
        await factory.InsertResourceAsync(retired, ct);
        var member = await factory.SignInAs(Role.Member);

        var items = await ListAsync(member.Client, string.Empty, ct);

        Assert.False(Lists(items, retired.Id));
        Assert.All(items, item => Assert.False(Json.Property(item, "retired").GetBoolean()));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_asking_for_retired_resources_still_never_sees_them()
    {
        var ct = TestContext.Current.CancellationToken;
        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000921"))
            .WithName("Disused Loft").Retired(RetiredAt).Build();
        await factory.InsertResourceAsync(retired, ct);
        var member = await factory.SignInAs(Role.Member);

        var items = await ListAsync(member.Client, "?includeRetired=true", ct);

        Assert.False(Lists(items, retired.Id));
        Assert.All(items, item => Assert.False(Json.Property(item, "retired").GetBoolean()));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Admin_asking_for_retired_resources_sees_them_marked_retired()
    {
        var ct = TestContext.Current.CancellationToken;
        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000931"))
            .WithName("Former Studio").WithSeats(10).WithFeatures("VideoConference").Retired(RetiredAt).Build();
        await factory.InsertResourceAsync(retired, ct);
        var admin = await factory.SignInAs(Role.Admin);

        var items = await ListAsync(admin.Client, "?includeRetired=true", ct);

        ReadBack.AssertListed(items, retired);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Admin_not_asking_for_retired_resources_does_not_see_them()
    {
        var ct = TestContext.Current.CancellationToken;
        var retired = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000941"))
            .WithName("Closed Booth").Retired(RetiredAt).Build();
        await factory.InsertResourceAsync(retired, ct);
        var admin = await factory.SignInAs(Role.Admin);

        var items = await ListAsync(admin.Client, string.Empty, ct);

        Assert.False(Lists(items, retired.Id));
    }

    [Fact]
    public async Task Type_filter_lists_only_resources_of_that_type()
    {
        var ct = TestContext.Current.CancellationToken;
        var car = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000951"))
            .WithName("Test Van 3").AsCar("TE57 VAN", 3).Build();
        var room = new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000952"))
            .WithName("Rowan").Build();
        await factory.InsertResourceAsync(car, ct);
        await factory.InsertResourceAsync(room, ct);
        var member = await factory.SignInAs(Role.Member);

        var items = await ListAsync(member.Client, "?type=Car", ct);

        ReadBack.AssertListed(items, car);
        Assert.False(Lists(items, room.Id));
        Assert.All(items, item => Assert.Equal("Car", Json.String(item, "type")));
    }

    [Fact]
    public async Task Page_size_1_returns_one_item_and_the_full_total()
    {
        var ct = TestContext.Current.CancellationToken;
        await factory.InsertResourceAsync(new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000961")).WithName("Birch").Build(), ct);
        await factory.InsertResourceAsync(new TestResourceBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000962")).WithName("Cedar").Build(), ct);
        var admin = await factory.SignInAs(Role.Admin);
        var all = await ListAsync(admin.Client, "?pageSize=100", ct);

        var response = await admin.Client.GetAsync("/api/resources?page=2&pageSize=1", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await Json.ReadAsync(response, ct);
        Assert.Single(Json.Array(page, "items"));
        Assert.Equal(2, Json.Property(page, "page").GetInt32());
        Assert.Equal(1, Json.Property(page, "pageSize").GetInt32());
        Assert.Equal(all.Count, Json.Property(page, "totalCount").GetInt32());
    }
}
