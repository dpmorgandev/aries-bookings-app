using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// <c>POST /api/bookings/{id}/check-in</c> (BOOK-7, api-contract C8.6, C8.6.1): the owner (the booking's for user or its
/// booker) checks in from 15 minutes before the start to 15 minutes after it; 200 the <c>Booking</c> with
/// <c>checkedInAt</c> set and one <c>booking.checked_in</c> entry on the request's channel (AUDIT-1). Another member or
/// an admin who is neither is 403 BOOK-4; an unknown id 404; a second check-in 409 BOOK-7 (C5.2); too early, too late,
/// a car, a block or a booking that is not <c>Confirmed</c> 422 BOOK-7. The app's clock stays at Tue 24/11/2026 09:00
/// in this class: a booking starting 09:15 has its window open, 09:30 is too early, 08:30 too late.
/// </summary>
public sealed class CheckInEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 85;
    private const string NowText = "2026-11-24T09:00:00Z";

    private static readonly DateTimeOffset QuarterPast = TestClock.Now.AddMinutes(15);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static Task<HttpResponseMessage> CheckInAsync(HttpClient client, Guid id, bool fromWebApp = false)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/bookings/{id}/check-in");
        if (fromWebApp)
        {
            request.Headers.Add("X-Client", "web");
        }

        return client.SendAsync(request, Ct);
    }

    /// <summary>A room of the test's own and one booking on it, inserted by SQL, starting at <paramref name="start"/> for an hour.</summary>
    private async Task<(TestResource Room, TestBooking Booking)> BookedAsync(
        int n, string roomName, Guid forUserId, DateTimeOffset start, Func<TestBookingBuilder, TestBookingBuilder>? shape = null)
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), roomName, 6, null, Ct);
        var builder = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(start, start.AddHours(1)).For(forUserId)
            .WithTitle("Morning stand-up");
        var booking = (shape is null ? builder : shape(builder)).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking);
    }

    /// <summary>
    /// A 422 BOOK-7 with BOOK-7 alone in <c>violations[]</c>, and the booking left as it was: not checked in, no
    /// <c>booking.checked_in</c> entry. (Only that action is looked for: a row already past its start + 15 min may also
    /// meet the release job, which writes its own entry.)
    /// </summary>
    private async Task<string?> AssertRefused422Async(HttpResponseMessage response, Guid bookingId)
    {
        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-7", Ct);
        Assert.Equal(["BOOK-7"], Problem.ViolationRuleIds(problem));
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "detail")), "A BOOK-7 refusal says which rule in plain words (C8.6.1.2).");
        Assert.Null(await BookingRows.CheckedInAtAsync(factory, bookingId, Ct));
        Assert.DoesNotContain(await AuditRows.ForEntityAsync(factory, bookingId, Ct), entry => entry.Action == "booking.checked_in");
        return Json.String(problem, "detail");
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task The_owner_checks_in_15_minutes_before_the_start_200_with_checkedInAt_and_reads_it_back()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedAsync(1, "Acacia", member.User.Id, QuarterPast);

        var response = await CheckInAsync(member.Client, booking.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = new ExpectedBooking(
            booking.Id, "Booking", "Active", room, "2026-11-24T09:15:00Z", "2026-11-24T10:15:00Z", 4, "Morning stand-up",
            Person.Of(member), Person.Of(member), null, null, null, "2026-11-23T09:00:00Z", CheckedInAt: NowText);
        BookingReadBack.AssertBooking(await Json.ReadAsync(response, Ct), expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
        Assert.Equal(TestClock.Now, await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_check_in_writes_one_booking_checked_in_entry_on_the_requests_channel()
    {
        var member = await factory.SharedMemberAsync();
        var (room, booking) = await BookedAsync(2, "Beech", member.User.Id, QuarterPast);

        var response = await CheckInAsync(member.Client, booking.Id, fromWebApp: true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entry = Assert.Single(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
        Assert.Equal("booking.checked_in", entry.Action);
        Assert.Equal("Booking", entry.EntityType);
        Assert.Equal(member.User.Id, entry.ActorUserId);
        Assert.Equal("Ui", entry.Channel);
        Assert.Equal(TestClock.Now, entry.OccurredAt);
        Assert.Equal(room.Id, entry.ResourceId);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-10")]
    public async Task The_admin_who_booked_it_for_a_member_is_its_booker_and_checks_in_200()
    {
        var admin = await factory.SharedAdminAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedAsync(3, "Cedar", other.Id, QuarterPast, builder => builder.MadeBy(admin.User.Id));

        var response = await CheckInAsync(admin.Client, booking.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(NowText, Json.String(await Json.ReadAsync(response, Ct), "checkedInAt"));
        Assert.Equal(TestClock.Now, await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-4")]
    public async Task Another_member_checking_in_is_403_BOOK_4_and_nothing_changes()
    {
        var member = await factory.SharedMemberAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedAsync(4, "Damson", other.Id, QuarterPast);

        var response = await CheckInAsync(member.Client, booking.Id);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Assert.Null(await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
        Assert.Empty(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-4")]
    public async Task An_admin_who_is_neither_for_user_nor_booker_is_403_BOOK_4()
    {
        var admin = await factory.SharedAdminAsync();
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        var (_, booking) = await BookedAsync(5, "Elm Court", other.Id, QuarterPast);

        var response = await CheckInAsync(admin.Client, booking.Id);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Assert.Null(await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_an_unknown_booking_is_404_with_a_ruleId()
    {
        var member = await factory.SharedMemberAsync();

        var response = await CheckInAsync(member.Client, Id(99));

        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 for an unknown booking names its rule (C2.4).");
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task A_second_check_in_is_409_BOOK_7_and_keeps_the_first_instant()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(6, "Fir", member.User.Id, QuarterPast);
        var first = TestClock.Now.AddMinutes(-10);
        await BookingRows.SetCheckedInAtAsync(factory, booking.Id, first, Ct);

        var response = await CheckInAsync(member.Client, booking.Id);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-7", Ct);
        Assert.Equal(first, await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
        Assert.Empty(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_30_minutes_before_the_start_is_422_BOOK_7_too_early()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(7, "Ginkgo", member.User.Id, TestClock.Now.AddMinutes(30));

        var response = await CheckInAsync(member.Client, booking.Id);

        await AssertRefused422Async(response, booking.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_30_minutes_after_the_start_is_422_BOOK_7_too_late()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(8, "Hawthorn", member.User.Id, TestClock.Now.AddMinutes(-30));

        var response = await CheckInAsync(member.Client, booking.Id);

        await AssertRefused422Async(response, booking.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_a_car_booking_is_422_BOOK_7()
    {
        var member = await factory.SharedMemberAsync();
        var car = new TestResourceBuilder().WithId(Id(9)).WithName("Test Runabout").AsCar("TE26 CKI", 4).Build();
        await factory.InsertResourceAsync(car, Ct);
        var booking = new TestBookingBuilder().WithId(Id(9)).OnResource(car.Id).From(QuarterPast, QuarterPast.AddHours(3))
            .For(member.User.Id).WithTitle("Site visit").Build();
        await BookingRows.InsertAsync(factory, booking, Ct);

        var response = await CheckInAsync(member.Client, booking.Id);

        await AssertRefused422Async(response, booking.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_a_pending_booking_is_422_BOOK_7()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(10, "Juniper", member.User.Id, QuarterPast, builder => builder.WithStatus("Pending"));

        var response = await CheckInAsync(member.Client, booking.Id);

        await AssertRefused422Async(response, booking.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_a_cancelled_booking_is_422_BOOK_7()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(
            11, "Kowhai", member.User.Id, QuarterPast, builder => builder.Cancelled(member.User.Id, TestClock.Now.AddHours(-1), "Plans changed"));

        var response = await CheckInAsync(member.Client, booking.Id);

        await AssertRefused422Async(response, booking.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Checking_in_a_released_booking_is_422_BOOK_7()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking) = await BookedAsync(12, "Laurel", member.User.Id, TestClock.Now.AddMinutes(-15), builder => builder.WithStatus("Released"));

        var response = await CheckInAsync(member.Client, booking.Id);

        await AssertRefused422Async(response, booking.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "RES-5")]
    public async Task Checking_in_a_block_as_the_admin_who_made_it_is_422_BOOK_7()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(13), "Magnolia", 6, null, Ct);
        var block = new TestBookingBuilder().WithId(Id(13)).OnResource(room.Id).From(QuarterPast, QuarterPast.AddHours(2))
            .AsBlock(admin.User.Id, "Refit: new blinds").Build();
        await BookingRows.InsertAsync(factory, block, Ct);

        var response = await CheckInAsync(admin.Client, block.Id);

        await AssertRefused422Async(response, block.Id);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    public async Task Each_kind_of_BOOK_7_refusal_says_which_in_its_own_words()
    {
        var member = await factory.SharedMemberAsync();
        var (_, early) = await BookedAsync(14, "Nutmeg", member.User.Id, TestClock.Now.AddMinutes(30));
        var (_, late) = await BookedAsync(15, "Olive", member.User.Id, TestClock.Now.AddMinutes(-30));
        var (_, pending) = await BookedAsync(16, "Pine", member.User.Id, QuarterPast, builder => builder.WithStatus("Pending"));
        var car = new TestResourceBuilder().WithId(Id(17)).WithName("Test Shuttle").AsCar("TE26 CKJ", 4).Build();
        await factory.InsertResourceAsync(car, Ct);
        var carTrip = new TestBookingBuilder().WithId(Id(17)).OnResource(car.Id).From(QuarterPast, QuarterPast.AddHours(3))
            .For(member.User.Id).WithTitle("Depot run").Build();
        await BookingRows.InsertAsync(factory, carTrip, Ct);

        string?[] details =
        [
            await AssertRefused422Async(await CheckInAsync(member.Client, early.Id), early.Id),
            await AssertRefused422Async(await CheckInAsync(member.Client, late.Id), late.Id),
            await AssertRefused422Async(await CheckInAsync(member.Client, pending.Id), pending.Id),
            await AssertRefused422Async(await CheckInAsync(member.Client, carTrip.Id), carTrip.Id),
        ];

        Assert.Equal(4, details.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Checking_in_without_a_token_is_401_USER_2()
    {
        var response = await CheckInAsync(factory.CreateClient(), Id(98));

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }
}
