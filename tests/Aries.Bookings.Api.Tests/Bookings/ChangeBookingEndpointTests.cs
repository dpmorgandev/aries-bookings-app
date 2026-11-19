using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// <c>PUT /api/bookings/{id}</c> <c>{start, end, attendees, title}</c> (BOOK-5, api-contract C8.6): owner or admin;
/// 200 <c>Booking</c>; every rule re-checked as if new, the booking itself ignored in the overlap; the same errors as
/// the create. One <c>booking.changed</c> entry (AUDIT-1).
/// </summary>
public sealed class ChangeBookingEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 42;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    /// <summary>A room of the test's own and a booking on it tomorrow 10:00–11:00 for <paramref name="userId"/>, inserted by SQL.</summary>
    private async Task<(TestResource Room, TestBooking Booking)> BookedRoomAsync(int n, string name, Guid userId, string title = "Design review")
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), name, 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).For(userId).WithTitle(title).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public async Task The_owner_moves_their_booking_200_and_reads_it_back()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedRoomAsync(1, "Ash", member.User.Id);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:30:00Z", 5, "Moved review"), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = new ExpectedBooking(
            booking.Id, "Booking", "Active", room, "2026-11-25T14:00:00Z", "2026-11-25T15:30:00Z", 5, "Moved review",
            Person.Of(member), Person.Of(member), null, null, null, "2026-11-23T09:00:00Z");
        BookingReadBack.AssertBooking(await Json.ReadAsync(response, Ct), expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_change_overlapping_its_own_old_slot_is_200_because_the_booking_ignores_itself()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedRoomAsync(2, "Beech", member.User.Id);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T10:30:00Z", "2026-11-25T11:30:00Z"), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("2026-11-25T10:30:00Z", Json.String(await Json.ReadAsync(response, Ct), "start"));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-9")]
    public async Task A_change_onto_another_booking_is_409_BOOK_1_naming_it_with_alternatives_and_nothing_changes()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedRoomAsync(3, "Chestnut", member.User.Id);
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(103)).OnResource(room.Id).From(Tomorrow(14), Tomorrow(15)).For(other.Id).Build(), Ct);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T14:30:00Z", "2026-11-25T15:30:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), BookingApi.Conflict(problem));
        Problem.AssertWords(
            problem, SignedWords.ResourceAlreadyBookedTitle, SignedWords.BookingClash("Chestnut", "14:00–15:00 on 25/11/2026", 0));
        _ = BookingApi.Alternatives(problem); // present on every 409 BOOK-1 from PUT, maybe empty (api-contract C2.5)
        var stored = await member.Client.GetAsync($"/api/bookings/{booking.Id}", Ct);
        Assert.Equal(HttpStatusCode.OK, stored.StatusCode);
        Assert.Equal("2026-11-25T10:00:00Z", Json.String(await Json.ReadAsync(stored, Ct), "start"));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_change_off_the_15_minute_grid_is_422_BOOK_2()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedRoomAsync(4, "Damson", member.User.Id);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T10:00:00Z", "2026-11-25T11:10:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-2", Ct);
        Problem.AssertSingleViolation(problem, "BOOK-2", SignedWords.RuleNotMet, SignedWords.EndOffGrid("25/11/2026 11:10"));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-2")]
    public async Task A_change_into_the_past_is_422_BOOK_2_as_if_new()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedRoomAsync(5, "Elm", member.User.Id);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-24T08:45:00Z", "2026-11-24T09:45:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-2", Ct);
        Problem.AssertSingleViolation(problem, "BOOK-2", SignedWords.RuleNotMet, SignedWords.StartPassed("24/11/2026 08:45"));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_Member_changing_another_users_booking_is_403_and_nothing_changes()
    {
        var member = await factory.SharedMemberAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedRoomAsync(6, "Fir", other.Id);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.NotYourBooking("change"));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public async Task An_Admin_changes_another_users_booking_200_and_it_stays_theirs()
    {
        var admin = await factory.SharedAdminAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (room, booking) = await BookedRoomAsync(7, "Gean", other.Id);

        var response = await Http.PutAsync(admin.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z", 3, "Moved by the office"), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = new ExpectedBooking(
            booking.Id, "Booking", "Active", room, "2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z", 3, "Moved by the office",
            Person.Of(other), Person.Of(other), null, null, null, "2026-11-23T09:00:00Z");
        await BookingReadBack.AssertBookingAsync(admin.Client, expected, Ct);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    public async Task Changing_an_unknown_booking_is_404()
    {
        var member = await factory.SharedMemberAsync();

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{Id(99)}", BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), Ct);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 from a use case names its rule (api-contract C2).");
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "API-3")]
    public async Task A_resourceId_in_the_change_body_is_400_because_the_resource_is_not_changed()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedRoomAsync(8, "Hornbeam", member.User.Id);

        var response = await Http.PutAsync(
            member.Client,
            $"/api/bookings/{booking.Id}",
            new { resourceId = room.Id, start = "2026-11-25T14:00:00Z", end = "2026-11-25T15:00:00Z", attendees = 4, title = "Planning" },
            Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.resourceId");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Changing_without_a_token_is_401_USER_2_and_the_owners_same_request_moves_it()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedRoomAsync(11, "Kanuka", member.User.Id);
        var body = BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z");

        var response = await Http.PutAsync(factory.CreateClient(), $"/api/bookings/{booking.Id}", body, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, type: "/problems/unauthenticated");
        // The 401 is this route's, not the platform's catch-all for unmapped /api paths: the owner's same request moves it.
        Assert.Equal(HttpStatusCode.OK, (await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", body, Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_moved_booking_frees_its_old_slot()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedRoomAsync(9, "Ilex", member.User.Id);
        var moved = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), Ct);
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);

        var body = await BookingApi.CreateAsync(member.Client, BookingApi.CreateBody(room.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);

        Assert.Equal("2026-11-25T10:00:00Z", Json.String(body, "start"));
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "BOOK-5")]
    public async Task A_change_records_one_booking_changed_entry_with_the_start_before_and_after()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedRoomAsync(10, "Juniper", member.User.Id);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{booking.Id}", BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entry = await AuditRows.AssertSingleAsync(factory, booking.Id, "booking.changed", "Booking", member.User.Id, "Api", Ct);
        Assert.Equal(room.Id, entry.ResourceId);
        Assert.NotNull(entry.Before("start"));
        Assert.NotNull(entry.After("start"));
        Assert.NotEqual(entry.Before("start"), entry.After("start"));
    }
}
