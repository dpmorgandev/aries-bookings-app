using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// <c>POST /api/bookings/{id}/cancellation</c> <c>{reason?}</c> (BOOK-4, api-contract C8.6): owner or admin; 200 the
/// cancelled <c>Booking</c> with who, when and why; the slot is freed and the booking stays in history; twice is 409
/// BOOK-4; a Member on another's is 403 BOOK-4; an admin on another's without a reason is 422 BOOK-4. One
/// <c>booking.cancelled</c> entry with the reason (AUDIT-1).
/// </summary>
public sealed class CancelBookingEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 43;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private async Task<(TestResource Room, TestBooking Booking)> BookedRoomAsync(int n, string name, Guid userId)
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), name, 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).For(userId).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking);
    }

    private static Task<HttpResponseMessage> CancelAsync(HttpClient client, Guid id, object body) =>
        Http.PostAsync(client, $"/api/bookings/{id}/cancellation", body, Ct);

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task The_booker_cancels_their_own_booking_200_Cancelled_with_who_and_when_and_reads_it_back()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedRoomAsync(1, "Alder", member.User.Id);

        var response = await CancelAsync(member.Client, booking.Id, new { });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = new ExpectedBooking(
            booking.Id, "Booking", "Cancelled", room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 4, "Design review",
            Person.Of(member), Person.Of(member), "2026-11-24T09:00:00Z", Person.Of(member), null, "2026-11-23T09:00:00Z");
        BookingReadBack.AssertBooking(await Json.ReadAsync(response, Ct), expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task The_booker_cancelling_with_a_reason_keeps_the_reason()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedRoomAsync(2, "Bay", member.User.Id);

        var response = await CancelAsync(member.Client, booking.Id, new { reason = "Meeting moved to Thursday" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Meeting moved to Thursday", Json.String(await Json.ReadAsync(response, Ct), "cancelReason"));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_cancelled_booking_frees_its_slot_for_a_new_booking()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedRoomAsync(3, "Cherry", member.User.Id);
        Assert.Equal(HttpStatusCode.OK, (await CancelAsync(member.Client, booking.Id, new { })).StatusCode);

        var body = await BookingApi.CreateAsync(member.Client, BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        Assert.Equal("Active", Json.String(body, "status"));
        Assert.Equal("Cancelled", await BookingRows.StatusAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "BOOK-6")]
    public async Task A_cancelled_booking_stays_in_the_bookers_list()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        var (_, booking) = await BookedRoomAsync(4, "Dogrose", member.User.Id);
        Assert.Equal(HttpStatusCode.OK, (await CancelAsync(member.Client, booking.Id, new { })).StatusCode);

        var response = await member.Client.GetAsync("/api/bookings", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = Assert.Single(Json.Array(await Json.ReadAsync(response, Ct), "items"));
        Assert.Equal(booking.Id, Json.Property(item, "id").GetGuid());
        Assert.Equal("Cancelled", Json.String(item, "status"));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task Cancelling_a_cancelled_booking_is_409_BOOK_4_and_keeps_the_first_cancellation()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(5), "Elder", 6, null, Ct);
        var cancelled = new TestBookingBuilder().WithId(Id(5)).OnResource(room.Id).For(member.User.Id)
            .Cancelled(member.User.Id, TestClock.Now.AddHours(-2), "Plans changed").Build();
        await BookingRows.InsertAsync(factory, cancelled, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await CancelAsync(member.Client, cancelled.Id, new { });

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-4", Ct);
        Problem.AssertWords(problem, SignedWords.AlreadyCancelledTitle, SignedWords.AlreadyCancelled);
        var stored = await member.Client.GetAsync($"/api/bookings/{cancelled.Id}", Ct);
        var body = await Json.ReadAsync(stored, Ct);
        Assert.Equal("2026-11-24T07:00:00Z", Json.String(body, "cancelledAt"));
        Assert.Equal("Plans changed", Json.String(body, "cancelReason"));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task A_Member_cancelling_another_users_booking_is_403_BOOK_4_and_it_stays_active()
    {
        var member = await factory.SharedMemberAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedRoomAsync(6, "Fig", other.Id);

        var response = await CancelAsync(member.Client, booking.Id, new { reason = "Not mine" });

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.NotYourBooking("cancel"));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task An_Admin_cancelling_another_users_booking_without_a_reason_is_422_BOOK_4_and_it_stays_active()
    {
        var admin = await factory.SharedAdminAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedRoomAsync(7, "Gorse", other.Id);

        var response = await CancelAsync(admin.Client, booking.Id, new { });

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-4", Ct);
        Problem.AssertSingleViolation(problem, "BOOK-4", SignedWords.RuleNotMet, SignedWords.CancelReasonNeeded);
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_Admin_cancels_another_users_booking_with_a_reason_200_and_records_it_once()
    {
        var admin = await factory.SharedAdminAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (room, booking) = await BookedRoomAsync(8, "Hazel", other.Id);

        var response = await CancelAsync(admin.Client, booking.Id, new { reason = "Room needed for the board" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = new ExpectedBooking(
            booking.Id, "Booking", "Cancelled", room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 4, "Design review",
            Person.Of(other), Person.Of(other), "2026-11-24T09:00:00Z", Person.Of(admin), "Room needed for the board", "2026-11-23T09:00:00Z");
        await BookingReadBack.AssertBookingAsync(admin.Client, expected, Ct);
        var entry = await AuditRows.AssertSingleAsync(factory, booking.Id, "booking.cancelled", "Booking", admin.User.Id, "Api", Ct);
        Assert.Equal("Room needed for the board", entry.Reason);
        Assert.Equal(room.Id, entry.ResourceId);
        Assert.Equal("Cancelled", entry.After("status"));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task An_Admin_cancels_their_own_booking_without_a_reason_200()
    {
        var admin = await factory.SharedAdminAsync();
        var (_, booking) = await BookedRoomAsync(9, "Ivy", admin.User.Id);

        var response = await CancelAsync(admin.Client, booking.Id, new { });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Cancelled", Json.String(await Json.ReadAsync(response, Ct), "status"));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    public async Task Cancelling_an_unknown_booking_is_404()
    {
        var member = await factory.SharedMemberAsync();

        var response = await CancelAsync(member.Client, Id(99), new { });

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 from a use case names its rule (api-contract C2).");
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "API-3")]
    public async Task An_unknown_field_in_the_cancellation_is_400_naming_it()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedRoomAsync(10, "Juniper", member.User.Id);

        var response = await CancelAsync(member.Client, booking.Id, new { reason = "Plans changed", notify = true });

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.notify");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Cancelling_without_a_token_is_401_USER_2_and_the_booking_stays_active_until_its_owner_cancels()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedRoomAsync(11, "Kowhai", member.User.Id);

        var response = await CancelAsync(factory.CreateClient(), booking.Id, new { });

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        // The 401 is this route's, not the platform's catch-all for unmapped /api paths: the owner's same request cancels.
        Assert.Equal(HttpStatusCode.OK, (await CancelAsync(member.Client, booking.Id, new { })).StatusCode);
    }
}
