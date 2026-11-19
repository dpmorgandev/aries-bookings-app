using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// <c>POST /api/bookings</c> <c>{resourceId, start, end, attendees, title}</c> (api-contract C8.6, C4): 201
/// <c>Booking</c> with <c>Location</c>; 409 BOOK-1 naming the conflicting slot with BOOK-9's <c>alternatives[]</c>;
/// 422 BOOK-2 and RES-2 with every violation; 400 shape; 401; 404. Instants are UTC with <c>Z</c> on the wire (UX-1).
/// One <c>booking.created</c> entry per write, none for a refusal (AUDIT-1).
/// </summary>
public sealed class CreateBookingEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 41;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private Task<TestResource> RoomAsync(int n, string name, int seats = 6, string[]? features = null) =>
        BookingApi.InsertRoomAsync(factory, Id(n), name, seats, features, Ct);

    /// <summary>Another Member's active booking on the room, inserted by SQL.</summary>
    private async Task<TestBooking> TakenAsync(int n, Guid roomId, DateTimeOffset start, DateTimeOffset end)
    {
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(roomId).From(start, end).For(other.Id).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return booking;
    }

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    /// <summary>A 422 with BOOK-2's one violation, its C2.8 words exact (<paramref name="detail"/> in London, UX-1 form).</summary>
    private static async Task<JsonElement> AssertBook2Async(HttpResponseMessage response, string detail)
    {
        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-2", Ct);
        Problem.AssertSingleViolation(problem, "BOOK-2", SignedWords.RuleNotMet, detail);
        return problem;
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_Member_books_a_free_slot_201_with_Location_and_reads_it_back()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(1, "Hawthorn");

        var response = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 5, "Supplier pitch"), Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var id = Json.Property(body, "id").GetGuid();
        Assert.Equal($"/api/bookings/{id}", Http.LocationPath(response));
        var expected = BookingReadBack.Active(id, room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 5, "Supplier pitch", Person.Of(member));
        BookingReadBack.AssertBooking(body, expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
    }

    [Fact]
    [Trait("Rule", "UX-1")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_slot_sent_with_a_plus_01_00_offset_is_stored_and_returned_in_UTC_with_Z()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(2, "Juniper");

        var body = await BookingApi.CreateAsync(
            member.Client, BookingApi.CreateBody(room.Id, "2026-11-25T15:00:00+01:00", "2026-11-25T16:30:00+01:00"), Ct);

        Assert.Equal("2026-11-25T14:00:00Z", Json.String(body, "start"));
        Assert.Equal("2026-11-25T15:30:00Z", Json.String(body, "end"));
        Assert.Equal("2026-11-24T09:00:00Z", Json.String(body, "createdAt"));
    }

    [Fact]
    [Trait("Rule", "UX-1")]
    [Trait("Rule", "API-3")]
    public async Task An_instant_without_an_offset_is_400_naming_it()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(3, "Kingsley");

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00", "2026-11-25T11:00:00Z"), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.start");
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task The_same_slot_again_is_409_BOOK_1_naming_the_conflicting_slot_and_writes_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(4, "Laurel");
        await TakenAsync(4, room.Id, Tomorrow(10), Tomorrow(11));
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Problem.AssertWords(
            problem, SignedWords.ResourceAlreadyBookedTitle, SignedWords.BookingClash("Laurel", "10:00–11:00 on 25/11/2026", 0));
        Assert.Equal(("2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), BookingApi.Conflict(problem));
        Assert.False(Json.Has(problem, "violations"), "A 409 has one violation and no violations[] (api-contract C2.4).");
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_slot_overlapping_the_second_half_of_a_booking_is_409_BOOK_1_naming_that_booking()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(5, "Magnolia");
        await TakenAsync(5, room.Id, Tomorrow(10), Tomorrow(11));

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:30:00Z", "2026-11-25T11:30:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(("2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), BookingApi.Conflict(problem));
        Problem.AssertWords(
            problem, SignedWords.ResourceAlreadyBookedTitle, SignedWords.BookingClash("Magnolia", "10:00–11:00 on 25/11/2026", 0));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_slot_starting_when_a_booking_ends_is_201_because_intervals_are_half_open()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(6, "Nutmeg");
        await TakenAsync(6, room.Id, Tomorrow(10), Tomorrow(11));

        var body = await BookingApi.CreateAsync(member.Client, BookingApi.CreateBody(room.Id, "2026-11-25T11:00:00Z", "2026-11-25T12:00:00Z"), Ct);

        Assert.Equal("2026-11-25T11:00:00Z", Json.String(body, "start"));
        Assert.Equal(2, await BookingRows.CountActiveAsync(factory, room.Id, Tomorrow(0), Tomorrow(23), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_slot_held_only_by_a_cancelled_booking_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(7, "Olive");
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(
            factory,
            new TestBookingBuilder().WithId(Id(7)).OnResource(room.Id).For(other.Id).Cancelled(other.Id, TestClock.Now.AddHours(-1), "Plans changed").Build(),
            Ct);

        var body = await BookingApi.CreateAsync(member.Client, BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        Assert.Equal("Active", Json.String(body, "status"));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "RES-5")]
    public async Task A_slot_inside_a_block_is_409_BOOK_1_naming_the_block()
    {
        var member = await factory.SharedMemberAsync();
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(8, "Pine");
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(8)).OnResource(room.Id).From(Tomorrow(9), Tomorrow(13)).AsBlock(admin.User.Id, "Refit: new carpet").Build(), Ct);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(("2026-11-25T09:00:00Z", "2026-11-25T13:00:00Z"), BookingApi.Conflict(problem));
        Problem.AssertWords(
            problem, SignedWords.ResourceAlreadyBookedTitle, SignedWords.BookingClash("Pine", "09:00–13:00 on 25/11/2026", 0));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "UX-1")]
    public async Task A_slot_inside_a_block_across_two_days_is_409_BOOK_1_naming_both_days_of_its_slot()
    {
        var member = await factory.SharedMemberAsync();
        var admin = await factory.SharedAdminAsync();
        var room = await RoomAsync(30, "Quince");
        var dayAfter = new DateTimeOffset(2026, 11, 26, 18, 0, 0, TimeSpan.Zero);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(30)).OnResource(room.Id).From(Tomorrow(8), dayAfter).AsBlock(admin.User.Id, "Refit: new carpet").Build(), Ct);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(("2026-11-25T08:00:00Z", "2026-11-26T18:00:00Z"), BookingApi.Conflict(problem));
        Problem.AssertWords(
            problem, SignedWords.ResourceAlreadyBookedTitle, SignedWords.BookingClash("Quince", "25/11/2026 08:00–26/11/2026 18:00", 0));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task An_end_before_the_start_is_422_BOOK_2_and_writes_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(20, "Willow");
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T11:00:00Z", "2026-11-25T10:00:00Z"), Ct);

        await AssertBook2Async(response, SignedWords.EndNotAfterStart("booking", "25/11/2026 10:00", "25/11/2026 11:00"));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task An_end_equal_to_the_start_is_422_BOOK_2()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(21, "Yarrow");

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T10:00:00Z"), Ct);

        await AssertBook2Async(response, SignedWords.EndNotAfterStart("booking", "25/11/2026 10:00", "25/11/2026 10:00"));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task A_start_at_10_05_off_the_15_minute_grid_is_422_BOOK_2()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(22, "Zelkova");

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:05:00Z", "2026-11-25T11:00:00Z"), Ct);

        await AssertBook2Async(response, SignedWords.StartOffGrid("25/11/2026 10:05"));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task An_end_at_11_10_off_the_15_minute_grid_is_422_BOOK_2_naming_the_end()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(31, "Rowan");

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:10:00Z"), Ct);

        await AssertBook2Async(response, SignedWords.EndOffGrid("25/11/2026 11:10"));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task A_start_15_minutes_before_now_is_422_BOOK_2()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(23, "Acacia");

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-24T08:45:00Z", "2026-11-24T09:45:00Z"), Ct);

        await AssertBook2Async(response, SignedWords.StartPassed("24/11/2026 08:45"));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task A_start_exactly_now_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(24, "Bramble");

        var body = await BookingApi.CreateAsync(member.Client, BookingApi.CreateBody(room.Id, "2026-11-24T09:00:00Z", "2026-11-24T10:00:00Z"), Ct);

        Assert.Equal("2026-11-24T09:00:00Z", Json.String(body, "start"));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    [Trait("Rule", "BOOK-1")]
    public async Task An_off_grid_slot_over_a_booking_is_422_BOOK_2_not_409_because_rules_come_before_the_overlap()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(25, "Camellia");
        await TakenAsync(25, room.Id, Tomorrow(10), Tomorrow(11));

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:05:00Z", "2026-11-25T11:00:00Z"), Ct);

        await AssertBook2Async(response, SignedWords.StartOffGrid("25/11/2026 10:05"));
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Booking_a_retired_room_is_422_RES_2()
    {
        var member = await factory.SharedMemberAsync();
        var retired = new TestResourceBuilder().WithId(Id(26)).WithName("Dogwood").Retired(TestClock.Now.AddDays(-1)).Build();
        await factory.InsertResourceAsync(retired, Ct);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(retired.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-2", Ct);
        Problem.AssertSingleViolation(problem, "RES-2", SignedWords.RuleNotMet, SignedWords.RetiredResource("Dogwood"));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task Booking_an_unknown_resource_is_404_naming_a_rule()
    {
        var member = await factory.SharedMemberAsync();

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(Id(99), "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 from a use case names its rule (api-contract C2).");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Booking_without_a_token_is_401_USER_2_and_writes_nothing_and_the_same_request_signed_in_is_201()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(27, "Elder");
        var body = BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z");

        var response = await Http.PostAsync(factory.CreateClient(), "/api/bookings", body, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        // The 401 is this route's, not the platform's catch-all for unmapped /api paths: signed in, the same request books.
        Assert.Equal(HttpStatusCode.Created, (await Http.PostAsync(member.Client, "/api/bookings", body, Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-1")]
    public async Task An_unknown_field_is_400_naming_it()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(28, "Fennel");

        var response = await Http.PostAsync(
            member.Client,
            "/api/bookings",
            new { resourceId = room.Id, start = "2026-11-25T10:00:00Z", end = "2026-11-25T11:00:00Z", attendees = 4, title = "Planning", colour = "red" },
            Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.colour");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-1")]
    public async Task An_empty_body_is_400_at_the_root()
    {
        var member = await factory.SharedMemberAsync();

        var response = await Http.SendRawJsonAsync(member.Client, HttpMethod.Post, "/api/bookings", string.Empty, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_literal_null_body_is_400_at_the_root()
    {
        var member = await factory.SharedMemberAsync();

        var response = await Http.SendRawJsonAsync(member.Client, HttpMethod.Post, "/api/bookings", "null", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$");
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_booking_records_one_booking_created_entry_with_who_when_what_and_channel()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(29, "Gardenia");

        var response = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct, fromWebApp: true);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, Ct), "id").GetGuid();
        var entry = await AuditRows.AssertSingleAsync(factory, id, "booking.created", "Booking", member.User.Id, "Ui", Ct);
        Assert.Equal(room.Id, entry.ResourceId);
        Assert.Null(entry.Before("start"));
        Assert.NotNull(entry.After("start"));
        Assert.Null(entry.Reason);
    }
}
