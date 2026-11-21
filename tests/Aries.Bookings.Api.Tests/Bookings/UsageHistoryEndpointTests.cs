using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// UTIL-2's usage history and API-4's paging on <c>GET /api/bookings</c> (api-contract C8.6, C9): an admin lists every
/// booking, filtered by resource, user, type and London date range, cancelled ones included with who and why, as
/// <c>Page&lt;Booking&gt;</c>. These filters were built with BOOK-6 (F4); F6 pins them for UTIL-2 and API-4.
/// </summary>
public sealed class UsageHistoryEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 84;

    private static readonly SemaphoreSlim SeedGate = new(1, 1);
    private static World? world;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Nov(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    private sealed record World(
        ApiFactory Factory, SignedInUser Admin, TestUser Mina, TestUser Omar, TestResource Hall, TestResource Estate,
        TestBooking H1, TestBooking H2, TestBooking H3, TestBooking H4, TestBooking H5);

    /// <summary>
    /// Hall: Mina 10 Nov, Omar 11 Nov (cancelled by the admin, "Client postponed"), Mina 13 Nov, Omar 20 Nov. The car
    /// Estate: Mina 12 Nov.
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
            var admin = await factory.SharedAdminAsync();
            var mina = await BookingApi.InsertMemberAsync(factory, Ct);
            var omar = await BookingApi.InsertMemberAsync(factory, Ct);
            var hall = await BookingApi.InsertRoomAsync(factory, Id(1), "History Hall", 10, null, Ct);
            var estate = new TestResourceBuilder().WithId(Id(2)).WithName("History Estate").AsCar("TE84 HIS", 5).Build();
            await factory.InsertResourceAsync(estate, Ct);
            var h1 = new TestBookingBuilder().WithId(Id(11)).OnResource(hall.Id).From(Nov(10, 10), Nov(10, 11)).For(mina.Id).WithTitle("Kick-off").Build();
            var h2 = new TestBookingBuilder().WithId(Id(12)).OnResource(hall.Id).From(Nov(11, 10), Nov(11, 11)).For(omar.Id).WithTitle("Vendor pitch")
                .Cancelled(admin.User.Id, Nov(9, 15), "Client postponed").Build();
            var h3 = new TestBookingBuilder().WithId(Id(13)).OnResource(estate.Id).From(Nov(12, 9), Nov(12, 12)).For(mina.Id).WithTitle("Site visit").Build();
            var h4 = new TestBookingBuilder().WithId(Id(14)).OnResource(hall.Id).From(Nov(13, 14), Nov(13, 15)).For(mina.Id).WithTitle("Retro").Build();
            var h5 = new TestBookingBuilder().WithId(Id(15)).OnResource(hall.Id).From(Nov(20, 10), Nov(20, 11)).For(omar.Id).WithTitle("Planning").Build();
            foreach (var booking in new[] { h1, h2, h3, h4, h5 })
            {
                await BookingRows.InsertAsync(factory, booking, Ct);
            }

            world = new World(factory, admin, mina, omar, hall, estate, h1, h2, h3, h4, h5);
            return world;
        }
        finally
        {
            SeedGate.Release();
        }
    }

    private static async Task<JsonElement> PageAsync(HttpClient client, string path)
    {
        var response = await client.GetAsync(path, Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Json.ReadAsync(response, Ct);
    }

    private static IReadOnlyList<Guid> Ids(JsonElement page) => [.. Json.Array(page, "items").Select(item => Json.Property(item, "id").GetGuid())];

    [Fact]
    [Trait("Rule", "UTIL-2")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_rooms_history_includes_the_cancelled_booking_with_who_cancelled_it_when_and_why()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Admin.Client, $"/api/bookings?resourceId={w.Hall.Id}&sort=start");

        Assert.Equal([w.H1.Id, w.H2.Id, w.H4.Id, w.H5.Id], Ids(page));
        var cancelled = Json.Array(page, "items")[1];
        Assert.Equal("Cancelled", Json.String(cancelled, "status"));
        BookingReadBack.AssertPerson(Json.Property(cancelled, "cancelledBy"), Person.Of(w.Admin));
        Assert.Equal("2026-11-09T15:00:00Z", Json.String(cancelled, "cancelledAt"));
        Assert.Equal("Client postponed", Json.String(cancelled, "cancelReason"));
        BookingReadBack.AssertPerson(Json.Property(cancelled, "bookedFor"), Person.Of(w.Omar));
    }

    [Fact]
    [Trait("Rule", "UTIL-2")]
    public async Task Filtering_by_user_lists_their_bookings_across_rooms_and_cars()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Admin.Client, $"/api/bookings?userId={w.Mina.Id}&sort=start");

        Assert.Equal([w.H1.Id, w.H3.Id, w.H4.Id], Ids(page));
    }

    [Fact]
    [Trait("Rule", "UTIL-2")]
    public async Task Filtering_by_type_Car_lists_the_car_bookings_only()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Admin.Client, "/api/bookings?type=Car");

        Assert.Equal([w.H3.Id], Ids(page));
    }

    [Fact]
    [Trait("Rule", "UTIL-2")]
    public async Task A_London_date_range_lists_the_bookings_starting_on_those_dates_inclusive()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Admin.Client, "/api/bookings?from=2026-11-11&to=2026-11-13&sort=start");

        Assert.Equal([w.H2.Id, w.H3.Id, w.H4.Id], Ids(page));
    }

    [Fact]
    [Trait("Rule", "API-4")]
    [Trait("Rule", "UTIL-2")]
    public async Task Page_2_of_size_2_walks_the_history_with_its_total()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Admin.Client, "/api/bookings?sort=start&page=2&pageSize=2");

        Assert.Equal([w.H3.Id, w.H4.Id], Ids(page));
        Assert.Equal(2, Json.Property(page, "page").GetInt32());
        Assert.Equal(2, Json.Property(page, "pageSize").GetInt32());
        Assert.Equal(5, Json.Property(page, "totalCount").GetInt32());
    }

    [Fact]
    [Trait("Rule", "API-4")]
    [Trait("Rule", "API-3")]
    public async Task A_pageSize_of_101_is_400_naming_pageSize()
    {
        var w = await WorldAsync();

        var response = await w.Admin.Client.GetAsync("/api/bookings?pageSize=101", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "pageSize");
    }
}
