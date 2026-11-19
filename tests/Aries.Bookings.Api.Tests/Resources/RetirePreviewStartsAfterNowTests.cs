using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// Finding F4/10 (RES-2, api-contract C8.6): <c>startsAfterNow=true</c> on <c>GET /api/bookings</c> keeps only rows whose
/// start is after the API's own clock, the same strict bound <c>affectedBookings</c> uses, so the retire preview
/// (<c>status=Active,Pending&amp;startsAfterNow=true&amp;sort=start</c>, no <c>from</c>) lists exactly what
/// <c>POST /api/resources/{id}/retirement</c> then returns. A booking that started earlier today, ended or still
/// running, or starts at exactly now, is in neither. A fresh database, the clock at Mon 23/11/2026 10:00 London (GMT).
/// </summary>
public sealed class RetirePreviewStartsAfterNowTests(SeedDayClockApiFactory factory) : IClassFixture<SeedDayClockApiFactory>
{
    private const int Class = 57;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset On(int day, int hour, int minute = 0) => new(2026, 11, day, hour, minute, 0, TimeSpan.Zero);

    private async Task<TestBooking> BookedAsync(
        int n, Guid roomId, Guid userId, DateTimeOffset start, DateTimeOffset end, string title, string status = "Confirmed")
    {
        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(roomId).From(start, end).For(userId)
            .WithTitle(title).WithStatus(status).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return booking;
    }

    private static async Task<JsonElement> RetireAsync(HttpClient admin, Guid roomId, string reason)
    {
        var retired = await Http.PostAsync(admin, $"/api/resources/{roomId}/retirement", new { reason }, Ct);
        Assert.Equal(HttpStatusCode.OK, retired.StatusCode);
        return await Json.ReadAsync(retired, Ct);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    [Trait("Finding", "F4/10")]
    public async Task The_preview_with_startsAfterNow_leaves_out_todays_ended_and_running_bookings_and_equals_affectedBookings()
    {
        var admin = await factory.SharedAdminAsync();
        var hampstead = await BookingApi.InsertRoomAsync(factory, Id(1), "Hampstead", 6, null, Ct);
        var booker = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookedAsync(11, hampstead.Id, booker.Id, On(23, 8), On(23, 9), "Early stand-up");
        await BookedAsync(12, hampstead.Id, booker.Id, On(23, 9, 30), On(23, 10, 30), "Supplier call");
        var laterToday = await BookedAsync(13, hampstead.Id, booker.Id, On(23, 14), On(23, 15), "Budget review");
        var tomorrow = await BookedAsync(14, hampstead.Id, booker.Id, On(24, 10), On(24, 11), "Planning");

        var read = await admin.Client.GetAsync(
            $"/api/bookings?resourceId={hampstead.Id}&status=Active,Pending&startsAfterNow=true&sort=start&pageSize=100", Ct);

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        var preview = await Json.ReadAsync(read, Ct);
        var previewItems = Json.Array(preview, "items");
        Assert.Equal([laterToday.Id, tomorrow.Id], BookingReadBack.Ids(previewItems));
        Assert.Equal(["Budget review", "Planning"], previewItems.Select(item => Json.String(item, "title")));
        Assert.Equal(2, Json.Property(preview, "totalCount").GetInt32());

        var affected = Json.Array(await RetireAsync(admin.Client, hampstead.Id, "Floor L3 closing for refurbishment"), "affectedBookings");

        Assert.Equal(2, affected.Count);
        Assert.Equal(BookingReadBack.Ids(previewItems), BookingReadBack.Ids(affected));
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    [Trait("Finding", "F4/10")]
    public async Task A_booking_starting_at_exactly_now_is_in_neither_the_preview_nor_affectedBookings()
    {
        var admin = await factory.SharedAdminAsync();
        var kew = await BookingApi.InsertRoomAsync(factory, Id(2), "Kew", 6, null, Ct);
        var booker = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookedAsync(21, kew.Id, booker.Id, On(23, 10), On(23, 11), "Starts at now");
        var pending = await BookedAsync(22, kew.Id, booker.Id, On(25, 9), On(25, 10), "Waiting for approval", status: "Pending");

        var read = await admin.Client.GetAsync($"/api/bookings?resourceId={kew.Id}&status=Active,Pending&startsAfterNow=true&sort=start", Ct);

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        var preview = await Json.ReadAsync(read, Ct);
        Assert.Equal([pending.Id], BookingReadBack.Ids(Json.Array(preview, "items")));
        Assert.Equal(1, Json.Property(preview, "totalCount").GetInt32());

        var affected = Json.Array(await RetireAsync(admin.Client, kew.Id, "Room handed back to landlord"), "affectedBookings");

        Assert.Equal([pending.Id], BookingReadBack.Ids(affected));
    }
}
