using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// <c>GET /api/bookings</c> and <c>GET /api/bookings/{id}</c> (BOOK-6, api-contract C8.6, C9): a Member sees their own
/// upcoming and past bookings, cancelled ones included with who and why, and another <c>userId</c> is 403; an admin
/// reads anyone's. <c>from</c> and <c>to</c> are London dates, inclusive; <c>sort</c> is <c>start</c> or <c>-start</c>.
/// </summary>
public sealed class ReadBookingsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 44;

    private static readonly SemaphoreSlim SeedGate = new(1, 1);
    private static World? world;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset On(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// The class's bookings, written once: the reader has a past booking (10 Nov), an upcoming one (26 Nov) and a
    /// cancelled upcoming one (27 Nov); someone else has one on 26 Nov.
    /// </summary>
    private sealed record World(
        ApiFactory Factory, SignedInUser Reader, TestUser Someone, TestResource Room, TestBooking Past, TestBooking Upcoming,
        TestBooking Cancelled, TestBooking Theirs);

    private async Task<World> WorldAsync()
    {
        await SeedGate.WaitAsync(Ct);
        try
        {
            if (world?.Factory == factory)
            {
                return world;
            }

            // The table first: until the migration exists this fails here, on an assertion, before any row or sign-in.
            await factory.AssertTableExistsAsync("bookings", Ct);
            var readerUser = factory.NewUser(Role.Member);
            await factory.InsertUserAsync(readerUser, Ct);
            var someone = await BookingApi.InsertMemberAsync(factory, Ct);
            var room = await BookingApi.InsertRoomAsync(factory, Id(1), "Kew Test", 6, null, Ct);
            var past = new TestBookingBuilder().WithId(Id(11)).OnResource(room.Id).From(On(10, 10), On(10, 11)).For(readerUser.Id)
                .WithTitle("Retro").Build();
            var upcoming = new TestBookingBuilder().WithId(Id(12)).OnResource(room.Id).From(On(26, 10), On(26, 11)).For(readerUser.Id)
                .WithTitle("Kick-off").Build();
            var cancelled = new TestBookingBuilder().WithId(Id(13)).OnResource(room.Id).From(On(27, 10), On(27, 11)).For(readerUser.Id)
                .WithTitle("Offsite prep").Cancelled(readerUser.Id, TestClock.Now.AddHours(-1), "Plans changed").Build();
            var theirs = new TestBookingBuilder().WithId(Id(14)).OnResource(room.Id).From(On(26, 14), On(26, 15)).For(someone.Id)
                .WithTitle("Their review").Build();
            foreach (var booking in new[] { past, upcoming, cancelled, theirs })
            {
                await BookingRows.InsertAsync(factory, booking, Ct);
            }

            var reader = new SignedInUser(await factory.SignInAgainAs(readerUser), readerUser, string.Empty);
            world = new World(factory, reader, someone, room, past, upcoming, cancelled, theirs);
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

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task A_Member_sees_their_own_upcoming_and_past_bookings_and_no_one_elses()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Reader.Client, "/api/bookings");

        Assert.Equal(
            new[] { w.Past.Id, w.Upcoming.Id, w.Cancelled.Id }.Order(),
            BookingReadBack.Ids(Json.Array(page, "items")).Order());
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task From_today_lists_only_upcoming_bookings_soonest_first()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Reader.Client, "/api/bookings?from=2026-11-24&sort=start");

        Assert.Equal([w.Upcoming.Id, w.Cancelled.Id], BookingReadBack.Ids(Json.Array(page, "items")));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task To_yesterday_lists_only_past_bookings_newest_first()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Reader.Client, "/api/bookings?to=2026-11-23&sort=-start");

        Assert.Equal([w.Past.Id], BookingReadBack.Ids(Json.Array(page, "items")));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task Sort_minus_start_lists_newest_first()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Reader.Client, "/api/bookings?sort=-start");

        Assert.Equal([w.Cancelled.Id, w.Upcoming.Id, w.Past.Id], BookingReadBack.Ids(Json.Array(page, "items")));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task The_list_includes_a_cancelled_booking_with_who_cancelled_it_when_and_why()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Reader.Client, "/api/bookings");

        var item = Assert.Single(Json.Array(page, "items"), booking => Json.Property(booking, "id").GetGuid() == w.Cancelled.Id);
        BookingReadBack.AssertBooking(item, new ExpectedBooking(
            w.Cancelled.Id, "Booking", "Cancelled", w.Room, "2026-11-27T10:00:00Z", "2026-11-27T11:00:00Z", 4, "Offsite prep",
            Person.Of(w.Reader), Person.Of(w.Reader), "2026-11-24T08:00:00Z", Person.Of(w.Reader), "Plans changed", "2026-11-23T09:00:00Z"));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task The_list_is_a_page_with_items_page_pageSize_and_totalCount()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Reader.Client, "/api/bookings?page=1&pageSize=2&sort=start");

        Assert.Equal([w.Past.Id, w.Upcoming.Id], BookingReadBack.Ids(Json.Array(page, "items")));
        Assert.Equal(1, Json.Property(page, "page").GetInt32());
        Assert.Equal(2, Json.Property(page, "pageSize").GetInt32());
        Assert.Equal(3, Json.Property(page, "totalCount").GetInt32());
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task A_Member_naming_their_own_userId_gets_their_bookings()
    {
        var w = await WorldAsync();

        var page = await PageAsync(w.Reader.Client, $"/api/bookings?userId={w.Reader.User.Id}");

        Assert.Equal(3, Json.Property(page, "totalCount").GetInt32());
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task A_Member_asking_for_another_users_bookings_is_403()
    {
        var w = await WorldAsync();

        var response = await w.Reader.Client.GetAsync($"/api/bookings?userId={w.Someone.Id}", Ct);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.Forbidden, Ct);
        Assert.Contains(Json.String(problem, "ruleId"), new[] { "BOOK-4", "USER-2" });
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task An_Admin_lists_another_users_bookings_by_userId()
    {
        var w = await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var page = await PageAsync(admin.Client, $"/api/bookings?userId={w.Someone.Id}");

        var item = Assert.Single(Json.Array(page, "items"));
        BookingReadBack.AssertBooking(item, new ExpectedBooking(
            w.Theirs.Id, "Booking", "Active", w.Room, "2026-11-26T14:00:00Z", "2026-11-26T15:00:00Z", 4, "Their review",
            Person.Of(w.Someone), Person.Of(w.Someone), null, null, null, "2026-11-23T09:00:00Z"));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task The_booker_reads_their_booking_by_id_in_full()
    {
        var w = await WorldAsync();

        await BookingReadBack.AssertBookingAsync(w.Reader.Client, new ExpectedBooking(
            w.Upcoming.Id, "Booking", "Active", w.Room, "2026-11-26T10:00:00Z", "2026-11-26T11:00:00Z", 4, "Kick-off",
            Person.Of(w.Reader), Person.Of(w.Reader), null, null, null, "2026-11-23T09:00:00Z"), Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task The_booker_reads_their_past_booking_by_id()
    {
        var w = await WorldAsync();

        var response = await w.Reader.Client.GetAsync($"/api/bookings/{w.Past.Id}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("2026-11-10T10:00:00Z", Json.String(await Json.ReadAsync(response, Ct), "start"));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_Member_reading_another_users_booking_is_403()
    {
        var w = await WorldAsync();

        var response = await w.Reader.Client.GetAsync($"/api/bookings/{w.Theirs.Id}", Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.NotYourBooking("view"));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task An_Admin_reads_another_users_booking_by_id()
    {
        var w = await WorldAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync($"/api/bookings/{w.Theirs.Id}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Their review", Json.String(await Json.ReadAsync(response, Ct), "title"));
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task Reading_an_unknown_booking_is_404()
    {
        var w = await WorldAsync();

        var response = await w.Reader.Client.GetAsync($"/api/bookings/{Id(99)}", Ct);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 from a use case names its rule (api-contract C2).");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Listing_bookings_without_a_token_is_401_USER_2_and_signed_in_is_200()
    {
        var w = await WorldAsync();

        var response = await factory.CreateClient().GetAsync("/api/bookings", Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        // The 401 is this route's, not the platform's catch-all for unmapped /api paths: signed in, the same request lists.
        Assert.Equal(HttpStatusCode.OK, (await w.Reader.Client.GetAsync("/api/bookings", Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-6")]
    public async Task An_unknown_query_parameter_is_400_naming_it()
    {
        var w = await WorldAsync();

        var response = await w.Reader.Client.GetAsync("/api/bookings?colour=red", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "colour");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-6")]
    public async Task A_sort_other_than_start_or_minus_start_is_400_naming_sort()
    {
        var w = await WorldAsync();

        var response = await w.Reader.Client.GetAsync("/api/bookings?sort=title", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "sort");
    }

    [Fact]
    [Trait("Rule", "BOOK-6")]
    public async Task Reading_bookings_writes_no_activity_entry()
    {
        var w = await WorldAsync();
        var before = await AuditRows.CountAsync(factory, Ct);

        await PageAsync(w.Reader.Client, "/api/bookings");

        Assert.Equal(before, await AuditRows.CountAsync(factory, Ct));
    }
}
