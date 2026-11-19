using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// RES-2 in F4 (api-contract C8.3): <c>POST /api/resources/{id}/retirement</c> returns
/// <c>{resource, affectedBookings: Booking[]}</c>, the resource's future active bookings, which stay active for the
/// admin to decide; past, cancelled and other resources' bookings are not listed. Booking it afterwards is 422 RES-2.
/// </summary>
public sealed class RetireResourceAffectedBookingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 48;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset On(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_lists_the_future_active_bookings_as_affected_and_keeps_them_active()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(1), "Mulberry", 6, null, Ct);
        var other = await BookingApi.InsertRoomAsync(factory, Id(2), "Nettle", 6, null, Ct);
        var someone = await BookingApi.InsertMemberAsync(factory, Ct);
        var future = new TestBookingBuilder().WithId(Id(11)).OnResource(room.Id).From(On(26, 10), On(26, 11)).For(someone.Id).Build();
        var past = new TestBookingBuilder().WithId(Id(12)).OnResource(room.Id).From(On(10, 10), On(10, 11)).For(someone.Id).Build();
        var cancelled = new TestBookingBuilder().WithId(Id(13)).OnResource(room.Id).From(On(27, 10), On(27, 11)).For(someone.Id)
            .Cancelled(someone.Id, TestClock.Now.AddHours(-1), null).Build();
        var elsewhere = new TestBookingBuilder().WithId(Id(14)).OnResource(other.Id).From(On(26, 10), On(26, 11)).For(someone.Id).Build();
        foreach (var booking in new[] { future, past, cancelled, elsewhere })
        {
            await BookingRows.InsertAsync(factory, booking, Ct);
        }

        var response = await Http.PostAsync(admin.Client, $"/api/resources/{room.Id}/retirement", new { reason = "Floor closing" }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var affected = Assert.Single(Json.Array(await Json.ReadAsync(response, Ct), "affectedBookings"));
        BookingReadBack.AssertBooking(affected, new ExpectedBooking(
            future.Id, "Booking", "Active", room, "2026-11-26T10:00:00Z", "2026-11-26T11:00:00Z", 4, "Design review",
            Person.Of(someone), Person.Of(someone), null, null, null, "2026-11-23T09:00:00Z"));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, future.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Booking_a_room_after_it_is_retired_is_422_RES_2()
    {
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(3), "Osier", 6, null, Ct);
        await factory.AssertTableExistsAsync("bookings", Ct);
        var retired = await Http.PostAsync(admin.Client, $"/api/resources/{room.Id}/retirement", new { reason = "Floor closing" }, Ct);
        Assert.Equal(HttpStatusCode.OK, retired.StatusCode);

        var response = await Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(room.Id, "2026-11-26T10:00:00Z", "2026-11-26T11:00:00Z"), Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "RES-2", Ct);
        Assert.Equal(0, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }
}
