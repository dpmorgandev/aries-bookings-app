using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// <c>GET /api/availability?type=&amp;start=&amp;end=&amp;attendees=&amp;features=</c> (RES-3, api-contract C8.4): 200
/// <c>AvailabilityResult[]</c> <c>{resource, rules, smallerAlternative}</c> with only the resources free and allowed for
/// <c>[start, end)</c>, by seats ascending. The class's rooms are written once; every test asks tomorrow 10:00–11:00.
/// </summary>
public sealed class AvailabilityEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 45;
    private const string Asked = "/api/availability?type=Room&start=2026-11-25T10:00:00Z&end=2026-11-25T11:00:00Z&attendees=3&features=Screen,Whiteboard";

    private static readonly SemaphoreSlim SeedGate = new(1, 1);
    private static ApiFactory? seededFor;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    /// <summary>
    /// Booked (Larch 6, 10–11), across the slot (Ivy 6, 10:30–11:30), blocked (Cedar 10), retired (Elm 8), too small
    /// (Birch 2), no whiteboard (Alder 5) and a car are out; free (Rowan 8), freed by a cancellation (Damson 12) and
    /// booked only until 10:00 (Holly 4) are in.
    /// </summary>
    private async Task SeedAsync()
    {
        await SeedGate.WaitAsync(Ct);
        try
        {
            if (seededFor == factory)
            {
                return;
            }

            await factory.AssertTableExistsAsync("bookings", Ct);
            var someone = await BookingApi.InsertMemberAsync(factory, Ct);
            var admin = await BookingApi.InsertMemberAsync(factory, Ct);
            var larch = await BookingApi.InsertRoomAsync(factory, Id(1), "Larch", 6, null, Ct);
            await BookingApi.InsertRoomAsync(factory, Id(2), "Rowan", 8, null, Ct);
            await BookingApi.InsertRoomAsync(factory, Id(3), "Birch", 2, null, Ct);
            await factory.InsertResourceAsync(
                new TestResourceBuilder().WithId(Id(4)).WithName("Elm").WithSeats(8).Retired(TestClock.Now.AddDays(-3)).Build(), Ct);
            var cedar = await BookingApi.InsertRoomAsync(factory, Id(5), "Cedar", 10, null, Ct);
            var damson = await BookingApi.InsertRoomAsync(factory, Id(6), "Damson", 12, ["Screen", "Whiteboard", "VideoConference"], Ct);
            var holly = await BookingApi.InsertRoomAsync(factory, Id(7), "Holly", 4, null, Ct);
            var ivy = await BookingApi.InsertRoomAsync(factory, Id(8), "Ivy", 6, null, Ct);
            await BookingApi.InsertRoomAsync(factory, Id(9), "Alder", 5, ["Screen"], Ct);
            await factory.InsertResourceAsync(new TestResourceBuilder().WithId(Id(10)).WithName("Test Hatch 45").AsCar("TE45 HAT", 4).Build(), Ct);

            await BookingRows.InsertAsync(factory, new TestBookingBuilder().WithId(Id(21)).OnResource(larch.Id).For(someone.Id).Build(), Ct);
            await BookingRows.InsertAsync(
                factory, new TestBookingBuilder().WithId(Id(22)).OnResource(ivy.Id).From(Tomorrow(10, 30), Tomorrow(11, 30)).For(someone.Id).Build(), Ct);
            await BookingRows.InsertAsync(
                factory, new TestBookingBuilder().WithId(Id(23)).OnResource(cedar.Id).From(Tomorrow(8), Tomorrow(18)).AsBlock(admin.Id, "Refit: new screen").Build(), Ct);
            await BookingRows.InsertAsync(
                factory, new TestBookingBuilder().WithId(Id(24)).OnResource(damson.Id).For(someone.Id).Cancelled(someone.Id, TestClock.Now.AddHours(-1), null).Build(), Ct);
            await BookingRows.InsertAsync(
                factory, new TestBookingBuilder().WithId(Id(25)).OnResource(holly.Id).From(Tomorrow(9), Tomorrow(10)).For(someone.Id).Build(), Ct);
            seededFor = factory;
        }
        finally
        {
            SeedGate.Release();
        }
    }

    private async Task<IReadOnlyList<JsonElement>> SearchAsync(string path = Asked)
    {
        await SeedAsync();
        var member = await factory.SharedMemberAsync();
        var response = await member.Client.GetAsync(path, Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        return [.. body.EnumerateArray()];
    }

    private static IReadOnlyList<string?> Names(IReadOnlyList<JsonElement> results) =>
        [.. results.Select(result => Json.String(Json.Property(result, "resource"), "name"))];

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task Only_the_free_allowed_rooms_with_the_seats_and_features_asked_are_listed()
    {
        var names = Names(await SearchAsync());

        Assert.Equal(["Damson", "Holly", "Rowan"], names.Order(StringComparer.Ordinal));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task Results_are_sorted_by_seats_ascending()
    {
        var results = await SearchAsync();

        Assert.Equal([4, 8, 12], results.Select(result => Json.Property(Json.Property(result, "resource"), "seats").GetInt32()));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_room_booked_in_or_across_the_slot_is_not_listed()
    {
        var names = Names(await SearchAsync());

        Assert.DoesNotContain("Larch", names);
        Assert.DoesNotContain("Ivy", names);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "RES-5")]
    public async Task A_blocked_room_is_not_listed()
    {
        Assert.DoesNotContain("Cedar", Names(await SearchAsync()));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "RES-2")]
    public async Task A_retired_room_is_not_listed()
    {
        Assert.DoesNotContain("Elm", Names(await SearchAsync()));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task A_room_too_small_or_missing_a_feature_asked_is_not_listed()
    {
        var names = Names(await SearchAsync());

        Assert.DoesNotContain("Birch", names);
        Assert.DoesNotContain("Alder", names);
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_room_whose_only_booking_in_the_slot_is_cancelled_is_listed()
    {
        Assert.Contains("Damson", Names(await SearchAsync()));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_room_booked_until_the_slot_starts_is_listed_because_intervals_are_half_open()
    {
        Assert.Contains("Holly", Names(await SearchAsync()));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task A_search_for_cars_lists_the_car_only()
    {
        var results = await SearchAsync("/api/availability?type=Car&start=2026-11-25T10:00:00Z&end=2026-11-25T11:00:00Z&attendees=2");

        var car = Json.Property(Assert.Single(results), "resource");
        Assert.Equal(Id(10), Json.Property(car, "id").GetGuid());
        Assert.Equal("TE45 HAT", Json.String(car, "plate"));
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task Each_result_carries_its_resource_rules_and_smallerAlternative()
    {
        var results = await SearchAsync();

        var rowan = Assert.Single(results, result => Json.String(Json.Property(result, "resource"), "name") == "Rowan");
        var resource = Json.Property(rowan, "resource");
        Assert.Equal(Id(2), Json.Property(resource, "id").GetGuid());
        Assert.Equal("Room", Json.String(resource, "type"));
        Assert.Equal(8, Json.Property(resource, "seats").GetInt32());
        Assert.Equal(JsonValueKind.Array, Json.Property(rowan, "rules").ValueKind);
        Assert.True(Json.Has(rowan, "smallerAlternative"), "Each result carries smallerAlternative (api-contract C8.4), null until UTIL-4.");
    }

    [Fact]
    [Trait("Rule", "RES-3")]
    public async Task A_search_writes_no_activity_entry()
    {
        await SeedAsync();
        var before = await AuditRows.CountAsync(factory, Ct);

        await SearchAsync();

        Assert.Equal(before, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Searching_without_a_token_is_401_USER_2_and_signed_in_is_200()
    {
        var response = await factory.CreateClient().GetAsync(Asked, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        // The 401 is this route's, not the platform's catch-all for unmapped /api paths: signed in, the same search answers.
        Assert.NotEmpty(await SearchAsync());
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "RES-3")]
    public async Task An_unknown_feature_is_400_naming_features()
    {
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync(
            "/api/availability?type=Room&start=2026-11-25T10:00:00Z&end=2026-11-25T11:00:00Z&attendees=3&features=Jacuzzi", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "features");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "RES-3")]
    public async Task An_unknown_query_parameter_is_400_naming_it()
    {
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync(Asked + "&floor=2", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "floor");
    }
}
