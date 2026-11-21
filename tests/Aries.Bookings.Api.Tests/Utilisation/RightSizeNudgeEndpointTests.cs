using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Utilisation;

/// <summary>
/// UTIL-4's right-size nudge on <c>GET /api/availability</c> (api-contract C8.4, data-model C9 step 5): each result's
/// <c>smallerAlternative</c> is a <c>ResourceSummary</c> of the free, allowed resource of the same type with the fewest
/// seats that still seats everyone and has every feature asked, when most of the result's seats would be empty; else
/// null. The edge is decided: api-contract C8.4 and data-model C9 step 5 agree on "attendees ÷ seats &lt; 0.5", so a
/// result exactly half full gets null; 4 people in the 8-seat room pin it.
/// The class's resources carry no constraints, so every free one is allowed. Slots are Wed 25 and Thu 26 Nov 2026.
/// </summary>
public sealed class RightSizeNudgeEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 82;
    private const string Wednesday = "start=2026-11-25T10:00:00Z&end=2026-11-25T11:00:00Z";
    private const string Thursday = "start=2026-11-26T10:00:00Z&end=2026-11-26T11:00:00Z";

    private static readonly SemaphoreSlim SeedGate = new(1, 1);
    private static World? world;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private sealed record World(
        ApiFactory Factory, TestResource Big, TestResource Mid, TestResource Small, TestResource ScreenOnly, TestResource Pool, TestResource Van);

    /// <summary>
    /// Rooms Big (12), Mid (8) and Small (4), each with a screen and a whiteboard; Screen Only (3, a screen); Pod (2,
    /// both) booked on Wednesday. Small is booked on Thursday. Cars Pool (5) and Van (3).
    /// </summary>
    private async Task<World> WorldAsync()
    {
        await SeedGate.WaitAsync(Ct);
        try
        {
            if (world?.Factory == factory)
            {
                return world;
            }

            await factory.AssertTableExistsAsync("bookings", Ct);
            var someone = await BookingApi.InsertMemberAsync(factory, Ct);
            var big = await BookingApi.InsertRoomAsync(factory, Id(1), "Nudge Big", 12, null, Ct);
            var mid = await BookingApi.InsertRoomAsync(factory, Id(2), "Nudge Mid", 8, null, Ct);
            var small = await BookingApi.InsertRoomAsync(factory, Id(3), "Nudge Small", 4, null, Ct);
            var screenOnly = await BookingApi.InsertRoomAsync(factory, Id(4), "Nudge Screen Only", 3, ["Screen"], Ct);
            var pod = await BookingApi.InsertRoomAsync(factory, Id(5), "Nudge Pod", 2, null, Ct);
            var pool = new TestResourceBuilder().WithId(Id(6)).WithName("Nudge Pool").AsCar("TE82 POL", 5).Build();
            var van = new TestResourceBuilder().WithId(Id(7)).WithName("Nudge Van").AsCar("TE82 VAN", 3).Build();
            await factory.InsertResourceAsync(pool, Ct);
            await factory.InsertResourceAsync(van, Ct);
            await BookingRows.InsertAsync(factory, new TestBookingBuilder().WithId(Id(21)).OnResource(pod.Id).For(someone.Id).Build(), Ct);
            await BookingRows.InsertAsync(
                factory,
                new TestBookingBuilder().WithId(Id(22)).OnResource(small.Id)
                    .From(new DateTimeOffset(2026, 11, 26, 10, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 26, 11, 0, 0, TimeSpan.Zero))
                    .For(someone.Id).Build(),
                Ct);
            world = new World(factory, big, mid, small, screenOnly, pool, van);
            return world;
        }
        finally
        {
            SeedGate.Release();
        }
    }

    private async Task<IReadOnlyList<JsonElement>> SearchAsync(string query)
    {
        await WorldAsync();
        var member = await factory.SharedMemberAsync();
        var response = await member.Client.GetAsync($"/api/availability?{query}", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        return [.. body.EnumerateArray()];
    }

    private static JsonElement Smaller(IReadOnlyList<JsonElement> results, TestResource resource)
    {
        var result = Assert.Single(results, item => Json.Property(Json.Property(item, "resource"), "id").GetGuid() == resource.Id);
        return Json.Property(result, "smallerAlternative");
    }

    /// <summary>A <c>ResourceSummary</c> (api-contract C9 amendment AC): <c>{id, name, type, seats, plate}</c>.</summary>
    private static void AssertSummary(JsonElement summary, TestResource expected)
    {
        Assert.Equal(JsonValueKind.Object, summary.ValueKind);
        Assert.Equal(expected.Id, Json.Property(summary, "id").GetGuid());
        Assert.Equal(expected.Name, Json.String(summary, "name"));
        Assert.Equal(expected.Type, Json.String(summary, "type"));
        Assert.Equal(expected.Seats, Json.Property(summary, "seats").GetInt32());
        Assert.Equal(expected.Plate, Json.String(summary, "plate"));
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public async Task Three_people_in_the_12_and_8_seat_rooms_are_nudged_to_the_free_4_seat_room()
    {
        var w = await WorldAsync();

        var results = await SearchAsync($"type=Room&{Wednesday}&attendees=3&features=Screen,Whiteboard");

        AssertSummary(Smaller(results, w.Big), w.Small);
        AssertSummary(Smaller(results, w.Mid), w.Small);
        Assert.Equal(JsonValueKind.Null, Smaller(results, w.Small).ValueKind);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public async Task Five_people_are_nudged_from_12_seats_to_8_and_not_from_8_seats_which_they_mostly_fill()
    {
        var w = await WorldAsync();

        var results = await SearchAsync($"type=Room&{Wednesday}&attendees=5&features=Screen,Whiteboard");

        AssertSummary(Smaller(results, w.Big), w.Mid);
        Assert.Equal(JsonValueKind.Null, Smaller(results, w.Mid).ValueKind);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public async Task F6_7_3_Four_people_fill_the_8_seat_room_exactly_half_and_get_no_nudge_while_12_seats_nudge_to_4()
    {
        var w = await WorldAsync();

        var results = await SearchAsync($"type=Room&{Wednesday}&attendees=4&features=Screen,Whiteboard");

        Assert.Equal(JsonValueKind.Null, Smaller(results, w.Mid).ValueKind);
        AssertSummary(Smaller(results, w.Big), w.Small);
        Assert.Equal(JsonValueKind.Null, Smaller(results, w.Small).ValueKind);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public async Task Asking_only_for_a_screen_nudges_three_people_to_the_3_seat_screen_room()
    {
        var w = await WorldAsync();

        var results = await SearchAsync($"type=Room&{Wednesday}&attendees=3&features=Screen");

        AssertSummary(Smaller(results, w.Big), w.ScreenOnly);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_smaller_room_booked_in_the_slot_is_not_offered_so_the_next_smallest_is()
    {
        var w = await WorldAsync();

        var results = await SearchAsync($"type=Room&{Thursday}&attendees=3&features=Screen,Whiteboard");

        Assert.DoesNotContain(results, item => Json.Property(Json.Property(item, "resource"), "id").GetGuid() == w.Small.Id);
        AssertSummary(Smaller(results, w.Big), w.Mid);
    }

    [Fact]
    [Trait("Rule", "UTIL-4")]
    public async Task One_person_in_the_5_seat_car_is_nudged_to_the_3_seat_van()
    {
        var w = await WorldAsync();

        var results = await SearchAsync($"type=Car&{Wednesday}&attendees=1");

        AssertSummary(Smaller(results, w.Pool), w.Van);
        Assert.Equal(JsonValueKind.Null, Smaller(results, w.Van).ValueKind);
    }
}
