using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// F8-3.8 to F8-3.10 (BOOK-7, api-contract C2.8, UX-1): the check-in problem words give their times in London HH:mm.
/// The app's clock is Tue 15/06/2027 08:00Z, 09:00 in British Summer Time, so a UTC HH:mm in a detail is an hour out
/// and fails here.
/// </summary>
public sealed class CheckInSummerTimeEndpointTests(SummerTimeClockApiFactory factory) : IClassFixture<SummerTimeClockApiFactory>
{
    private const int Class = 91;

    private static readonly DateTimeOffset Now = SummerTimeClockApiFactory.SummerNow;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static Task<HttpResponseMessage> CheckInAsync(HttpClient client, Guid id) =>
        client.SendAsync(new HttpRequestMessage(HttpMethod.Post, $"/api/bookings/{id}/check-in"), Ct);

    /// <summary>A room of the test's own and one hour-long Confirmed booking on it from <paramref name="start"/>, by SQL.</summary>
    private async Task<TestBooking> BookedAsync(int n, string roomName, Guid forUserId, DateTimeOffset start)
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), roomName, 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(start, start.AddHours(1)).For(forUserId)
            .WithTitle("Summer stand-up").Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return booking;
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "UX-1")]
    public async Task Too_early_in_summer_time_says_check_in_opens_at_the_London_09_15_not_the_UTC_08_15()
    {
        var member = await factory.SharedMemberAsync();
        var booking = await BookedAsync(1, "Quince", member.User.Id, Now.AddMinutes(30));

        var response = await CheckInAsync(member.Client, booking.Id);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-7", Ct);
        Problem.AssertSingleViolation(
            problem, "BOOK-7", "Check-in not open yet", "Check-in for Quince opens at 09:15, 15 min before the start. Check in from then.");
        Assert.Null(await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "UX-1")]
    public async Task Too_late_in_summer_time_says_check_in_closed_at_the_London_08_45_not_the_UTC_07_45()
    {
        var member = await factory.SharedMemberAsync();
        var booking = await BookedAsync(2, "Rowan", member.User.Id, Now.AddMinutes(-30));

        var response = await CheckInAsync(member.Client, booking.Id);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-7", Ct);
        Problem.AssertSingleViolation(
            problem, "BOOK-7", "Check-in closed", "Check-in for Rowan closed at 08:45, 15 min after the start. Book it again if you still need it.");
        Assert.Null(await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "UX-1")]
    public async Task A_second_check_in_in_summer_time_says_the_London_08_50_not_the_UTC_07_50()
    {
        var member = await factory.SharedMemberAsync();
        var booking = await BookedAsync(3, "Sorrel", member.User.Id, Now.AddMinutes(15));
        var first = Now.AddMinutes(-10);
        await BookingRows.SetCheckedInAtAsync(factory, booking.Id, first, Ct);

        var response = await CheckInAsync(member.Client, booking.Id);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-7", Ct);
        Problem.AssertWords(problem, "Already checked in", "You checked in to Sorrel at 08:50, so nothing changed.");
        Assert.Equal(first, await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
    }
}
