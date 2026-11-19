using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// <c>POST /api/resources/{id}/blocks</c> <c>{start, end, reason, cancelClashes}</c> (RES-5, api-contract C8.3): Admin
/// only. No clashes: 201 <c>{block: Booking, clashingBookings: []}</c>. Clashes with <c>cancelClashes: false</c>: 409
/// BOOK-1 listing <c>clashingBookings[]</c>, nothing written. With <c>true</c>: 201, those bookings cancelled with the
/// block's reason in the same transaction. A block holds the slot like a booking and is lifted by cancelling it.
/// </summary>
public sealed class BlockEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 47;
    private const string Reason = "Refit: new carpet";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static string BlocksOf(Guid id) => $"/api/resources/{id}/blocks";

    private static DateTimeOffset On(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    private async Task<TestBooking> BookedAsync(int n, Guid roomId, Guid userId, DateTimeOffset start, DateTimeOffset end)
    {
        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(roomId).From(start, end).For(userId).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return booking;
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    public async Task An_Admin_blocks_a_free_period_201_with_the_block_and_no_clashes_and_reads_it_back()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(1), "Arbutus", 6, null, Ct);

        var response = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Empty(Json.Array(body, "clashingBookings"));
        var block = Json.Property(body, "block");
        var expected = new ExpectedBooking(
            Json.Property(block, "id").GetGuid(), "Block", "Active", room, "2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", null, null,
            null, Person.Of(admin), null, null, null, "2026-11-24T09:00:00Z");
        BookingReadBack.AssertBooking(block, expected);
        await BookingReadBack.AssertBookingAsync(admin.Client, expected, Ct);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_block_over_bookings_without_cancelClashes_is_409_BOOK_1_listing_them_and_writes_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(2), "Buckthorn", 6, null, Ct);
        var someone = await BookingApi.InsertMemberAsync(factory, Ct);
        var morning = await BookedAsync(2, room.Id, someone.Id, On(26, 10), On(26, 11));
        var afternoon = await BookedAsync(3, room.Id, someone.Id, On(26, 14), On(26, 15));
        await BookedAsync(4, room.Id, someone.Id, On(27, 10), On(27, 11));
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(
            new[] { morning.Id, afternoon.Id }.Order(),
            BookingReadBack.Ids(Json.Array(problem, "clashingBookings")).Order());
        Assert.Equal(SignedWords.BlockClashTitle, Json.String(problem, "title"));
        Assert.Equal(SignedWords.BookingsClashWithBlock(2, "Buckthorn"), Json.String(problem, "detail"));
        Assert.Equal(3, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, morning.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_block_over_one_booking_without_cancelClashes_is_409_BOOK_1_in_the_signed_one_booking_words()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(17), "Nikau", 6, null, Ct);
        var someone = await BookingApi.InsertMemberAsync(factory, Ct);
        var clashing = await BookedAsync(17, room.Id, someone.Id, On(26, 10), On(26, 11));

        var response = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Problem.AssertWords(problem, SignedWords.BlockClashTitle, SignedWords.OneBookingClashesWithBlock("Nikau"));
        Assert.Equal([clashing.Id], BookingReadBack.Ids(Json.Array(problem, "clashingBookings")));
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, clashing.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_block_with_cancelClashes_true_is_201_and_cancels_the_clashing_bookings_with_the_blocks_reason()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(5), "Cypress", 6, null, Ct);
        var someone = await BookingApi.InsertMemberAsync(factory, Ct);
        var clashing = await BookedAsync(5, room.Id, someone.Id, On(26, 10), On(26, 11));
        var untouched = await BookedAsync(6, room.Id, someone.Id, On(27, 10), On(27, 11));

        var response = await Http.PostAsync(
            admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason, cancelClashes: true), Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        var listed = Assert.Single(Json.Array(body, "clashingBookings"));
        var expected = new ExpectedBooking(
            clashing.Id, "Booking", "Cancelled", room, "2026-11-26T10:00:00Z", "2026-11-26T11:00:00Z", 4, "Design review",
            Person.Of(someone), Person.Of(someone), "2026-11-24T09:00:00Z", Person.Of(admin), Reason, "2026-11-23T09:00:00Z");
        BookingReadBack.AssertBooking(listed, expected);
        await BookingReadBack.AssertBookingAsync(admin.Client, expected, Ct);
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, untouched.Id, Ct));
        var blockId = Json.Property(Json.Property(body, "block"), "id").GetGuid();
        var blockEntry = await AuditRows.AssertSingleAsync(factory, blockId, "block.created", "Block", admin.User.Id, "Api", Ct);
        Assert.Equal(room.Id, blockEntry.ResourceId);
        Assert.Equal(Reason, blockEntry.Reason);
        var cancelEntry = await AuditRows.AssertSingleAsync(factory, clashing.Id, "booking.cancelled", "Booking", admin.User.Id, "Api", Ct);
        Assert.Equal(Reason, cancelEntry.Reason);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_block_holds_its_period_so_a_booking_inside_it_is_409_BOOK_1()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(7), "Deodar", 6, null, Ct);
        var blocked = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);
        Assert.Equal(HttpStatusCode.Created, blocked.StatusCode);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-26T10:00:00Z", "2026-11-26T11:00:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z"), BookingApi.Conflict(problem));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Cancelling_a_block_lifts_it_so_the_period_can_be_booked_and_records_block_cancelled()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(8), "Eucalyptus", 6, null, Ct);
        var blocked = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);
        Assert.Equal(HttpStatusCode.Created, blocked.StatusCode);
        var blockId = Json.Property(Json.Property(await Json.ReadAsync(blocked, Ct), "block"), "id").GetGuid();

        var lifted = await Http.PostAsync(admin.Client, $"/api/bookings/{blockId}/cancellation", new { reason = "Refit postponed" }, Ct);

        Assert.Equal(HttpStatusCode.OK, lifted.StatusCode);
        Assert.Equal("Cancelled", Json.String(await Json.ReadAsync(lifted, Ct), "status"));
        var entry = await AuditRows.AssertSingleAsync(factory, blockId, "block.cancelled", "Block", admin.User.Id, "Api", Ct);
        Assert.Equal("Refit postponed", entry.Reason);
        var booked = await BookingApi.CreateAsync(member.Client, BookingApi.CreateBody(room.Id, "2026-11-26T10:00:00Z", "2026-11-26T11:00:00Z"), Ct);
        Assert.Equal("Active", Json.String(booked, "status"));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_block_ending_before_it_starts_is_422_BOOK_2()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(9), "Filbert", 6, null, Ct);

        var response = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T18:00:00Z", "2026-11-26T08:00:00Z", Reason), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-2", Ct);
        Problem.AssertSingleViolation(
            problem, "BOOK-2", SignedWords.RuleNotMet, SignedWords.EndNotAfterStart("block", "26/11/2026 08:00", "26/11/2026 18:00"));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-2")]
    [Trait("Rule", "UX-1")]
    public async Task A_block_in_BST_ending_before_it_starts_is_422_BOOK_2_naming_both_times_in_London_time()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(19), "Ponga", 6, null, Ct);

        // Thu 1 Apr 2027 is BST (UTC+1): 17:00Z is 18:00 in London, 07:00Z is 08:00.
        var response = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2027-04-01T17:00:00Z", "2027-04-01T07:00:00Z", Reason), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-2", Ct);
        Problem.AssertSingleViolation(
            problem, "BOOK-2", SignedWords.RuleNotMet, SignedWords.EndNotAfterStart("block", "01/04/2027 08:00", "01/04/2027 18:00"));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_block_starting_in_the_past_is_422_BOOK_2()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(10), "Ginkgo", 6, null, Ct);

        var response = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-24T08:00:00Z", "2026-11-24T18:00:00Z", Reason), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-2", Ct);
        Problem.AssertSingleViolation(problem, "BOOK-2", SignedWords.RuleNotMet, SignedWords.StartPassed("24/11/2026 08:00"));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "RES-2")]
    public async Task A_block_on_a_retired_room_is_422_RES_2_and_writes_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        var retired = new TestResourceBuilder().WithId(Id(20)).WithName("Rimu").Retired(TestClock.Now.AddDays(-1)).Build();
        await factory.InsertResourceAsync(retired, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, BlocksOf(retired.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-2", Ct);
        Problem.AssertSingleViolation(problem, "RES-2", SignedWords.RuleNotMet, SignedWords.RetiredResource("Rimu"));
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, retired.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_blocking_a_room_is_403_USER_2_and_writes_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(11), "Hackberry", 6, null, Ct);

        var response = await Http.PostAsync(member.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", Ct);
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    public async Task Blocking_an_unknown_resource_is_404()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, BlocksOf(Id(99)), BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason), Ct);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 from a use case names its rule (api-contract C2).");
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "API-3")]
    public async Task A_block_without_a_reason_is_400_naming_reason()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(12), "Ironwood", 6, null, Ct);

        var response = await Http.PostAsync(
            admin.Client, BlocksOf(room.Id), new { start = "2026-11-26T08:00:00Z", end = "2026-11-26T18:00:00Z", cancelClashes = false }, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.reason");
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_field_in_the_block_is_400_naming_it()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(13), "Jacaranda", 6, null, Ct);

        var response = await Http.PostAsync(
            admin.Client, BlocksOf(room.Id), new { start = "2026-11-26T08:00:00Z", end = "2026-11-26T18:00:00Z", reason = Reason, cancelClashes = false, notify = true }, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.notify");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Blocking_without_a_token_is_401_USER_2_and_writes_nothing_and_an_Admins_same_request_is_201()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(16), "Matai", 6, null, Ct);
        var body = BookingApi.BlockBody("2026-11-26T08:00:00Z", "2026-11-26T18:00:00Z", Reason);

        var response = await Http.PostAsync(factory.CreateClient(), BlocksOf(room.Id), body, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
        // The 401 is this route's, not the platform's catch-all for unmapped /api paths: an Admin's same request blocks.
        Assert.Equal(HttpStatusCode.Created, (await Http.PostAsync(admin.Client, BlocksOf(room.Id), body, Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "RES-3")]
    public async Task A_blocked_room_is_not_offered_by_availability_in_the_blocked_period()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(14), "Kowhai", 6, null, Ct);
        var blocked = await Http.PostAsync(admin.Client, BlocksOf(room.Id), BookingApi.BlockBody("2026-11-30T08:00:00Z", "2026-11-30T18:00:00Z", Reason), Ct);
        Assert.Equal(HttpStatusCode.Created, blocked.StatusCode);

        var response = await member.Client.GetAsync("/api/availability?type=Room&start=2026-11-30T10:00:00Z&end=2026-11-30T11:00:00Z&attendees=2", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await Json.ReadAsync(response, Ct)).EnumerateArray();
        Assert.DoesNotContain(results, result => Json.Property(Json.Property(result, "resource"), "id").GetGuid() == room.Id);
    }
}
