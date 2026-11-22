using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// Bug 3, item 5 (API-3; api-contract C2.4, C2.7, C4): a booking at the very edge of the calendar is answered by the
/// rules it breaks, never a 500. CON-4's walk over open days stepped one day before <c>0001-01-01</c> and one day after
/// <c>9999-12-31</c>, and threw. Each room here has its own Mon–Fri 08:00–19:00 window (CON-4) and a 60-day horizon
/// (CON-3), so every slot below breaks known rules: a start in year 1 has already passed (BOOK-2) and lies outside the
/// window; a slot on 31/12/9999 22:00–23:45 is too far ahead and outside the window. Nothing is written.
/// </summary>
public sealed class ExtremeInstantBookingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 92;

    private const string FirstInstant = "0001-01-01T00:00:00Z";
    private const string FirstHourEnd = "0001-01-01T01:00:00Z";
    private const string LastEveningStart = "9999-12-31T22:00:00Z";
    private const string LastQuarterStart = "9999-12-31T23:45:00Z";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    /// <summary>A room of the test's own with office hours and a 60-day horizon of its own (data-model C3).</summary>
    private async Task<TestResource> RoomAsync(int n, string name)
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), name, 6, null, Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "AvailabilityWindow", ConstraintRows.Weekdays(8, 19), Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "Horizon", new ConstraintRows.Values(Days: 60), Ct);
        return room;
    }

    private static async Task<JsonElement> AssertRulesAsync(HttpResponseMessage response, params string[] ruleIds)
    {
        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, ruleIds[0], Ct);
        Assert.Equal(ruleIds, Problem.ViolationRuleIds(problem));
        return problem;
    }

    /// <summary>
    /// As <see cref="AssertRulesAsync"/>, but each rule once: how many BOOK-2 lines 01/01/0001 earns depends on the
    /// host's zone data. Linux (IANA) gives London in year 1 its local mean time, −00:01:15, so 01:00Z falls off the
    /// 15-minute grid and adds a BOOK-2 line; Windows has no such offset. The rules broken, and their order, are the
    /// same everywhere.
    /// </summary>
    private static async Task AssertRuleSetAsync(HttpResponseMessage response, params string[] ruleIds)
    {
        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, ruleIds[0], Ct);
        Assert.Equal(ruleIds, Problem.ViolationRuleIds(problem).Distinct());
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-2")]
    [Trait("Rule", "CON-4")]
    public async Task A_booking_starting_at_the_first_instant_of_the_calendar_is_422_BOOK_2_and_CON_4_not_500()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(1, "Larkspur");

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, FirstInstant, FirstHourEnd), Ct);

        await AssertRuleSetAsync(response, "CON-4", "BOOK-2");
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "CON-3")]
    [Trait("Rule", "CON-4")]
    public async Task A_booking_on_the_last_evening_of_the_calendar_is_422_CON_3_and_CON_4_not_500()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(2, "Marigold");

        var response = await Http.PostAsync(
            member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, LastEveningStart, LastQuarterStart), Ct);

        var problem = await AssertRulesAsync(response, "CON-3", "CON-4");
        Assert.False(Json.Has(problem, "alternatives"), "CON-3 is not in api-contract C2.5's list, so this 422 offers no alternatives.");
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-4")]
    public async Task Changing_a_booking_to_start_at_the_first_instant_is_422_BOOK_2_and_CON_4_and_it_keeps_its_slot()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(3, "Nasturtium");
        var mine = new TestBookingBuilder().WithId(Id(13)).OnResource(room.Id).For(member.User.Id).WithTitle("Garden plans").Build();
        await BookingRows.InsertAsync(factory, mine, Ct);

        var response = await Http.PutAsync(member.Client, $"/api/bookings/{mine.Id}", BookingApi.ChangeBody(FirstInstant, FirstHourEnd), Ct);

        await AssertRuleSetAsync(response, "CON-4", "BOOK-2");
        await BookingReadBack.AssertBookingAsync(member.Client, KeptSlot(mine, room, member), Ct);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "CON-4")]
    public async Task Changing_a_booking_to_the_last_evening_of_the_calendar_is_422_CON_3_and_CON_4_and_it_keeps_its_slot()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(4, "Oleander");
        var mine = new TestBookingBuilder().WithId(Id(14)).OnResource(room.Id).For(member.User.Id).WithTitle("Pond survey").Build();
        await BookingRows.InsertAsync(factory, mine, Ct);

        var response = await Http.PutAsync(
            member.Client, $"/api/bookings/{mine.Id}", BookingApi.ChangeBody(LastEveningStart, LastQuarterStart), Ct);

        await AssertRulesAsync(response, "CON-3", "CON-4");
        await BookingReadBack.AssertBookingAsync(member.Client, KeptSlot(mine, room, member), Ct);
    }

    /// <summary>The booking as it was inserted: Wed 25/11/2026 10:00–11:00, 4 people, made at the builder's 23/11/2026 09:00.</summary>
    private static ExpectedBooking KeptSlot(TestBooking booking, TestResource room, SignedInUser member)
    {
        var kept = BookingReadBack.Active(
            booking.Id, room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 4, booking.Title!, Person.Of(member));
        return kept with { CreatedAt = "2026-11-23T09:00:00Z" };
    }
}
