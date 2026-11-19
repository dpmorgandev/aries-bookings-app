using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// Finding F4/4, F4-4.3 (RES-2, api-contract C8.3, C8.6): the retire preview's read,
/// <c>GET /api/bookings?resourceId=&amp;status=Active,Pending&amp;startsAfterNow=true&amp;sort=start</c> (no <c>from</c>,
/// F4/10), lists the same bookings,
/// in the same order, that <c>POST /api/resources/{id}/retirement</c> then returns in <c>affectedBookings</c>, the
/// Pending one included. A fresh database with its own room, the clock at Mon 23/11/2026 10:00 London.
/// </summary>
public sealed class RetirePreviewTests(SeedDayClockApiFactory factory) : IClassFixture<SeedDayClockApiFactory>
{
    private const int Class = 55;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset On(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("Rule", "RES-2")]
    [Trait("Finding", "F4/4")]
    [Trait("Finding", "F4/10")]
    public async Task The_retire_preview_read_lists_the_same_bookings_in_the_same_order_as_the_retirements_affectedBookings_Pending_included()
    {
        var admin = await factory.SharedAdminAsync();
        var hampstead = await BookingApi.InsertRoomAsync(factory, Id(1), "Hampstead", 6, null, Ct);
        var booker = await BookingApi.InsertMemberAsync(factory, Ct);
        var confirmed = new TestBookingBuilder().WithId(Id(11)).OnResource(hampstead.Id).From(On(26, 10), On(26, 11)).For(booker.Id)
            .WithTitle("Supplier call").Build();
        var pending = new TestBookingBuilder().WithId(Id(12)).OnResource(hampstead.Id).From(On(27, 14), On(27, 15)).For(booker.Id)
            .WithTitle("Budget review").WithStatus("Pending").Build();
        await BookingRows.InsertAsync(factory, confirmed, Ct);
        await BookingRows.InsertAsync(factory, pending, Ct);

        // F4/10: the preview's request is the one api-contract C8.6 pins, startsAfterNow=true in place of from, so
        // F4-4.3 keeps proving the status set (Pending included) on the request the screen sends.
        var read = await admin.Client.GetAsync(
            $"/api/bookings?resourceId={hampstead.Id}&status=Active,Pending&startsAfterNow=true&sort=start", Ct);

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        var preview = await Json.ReadAsync(read, Ct);
        var previewIds = BookingReadBack.Ids(Json.Array(preview, "items"));
        Assert.Equal([confirmed.Id, pending.Id], previewIds);

        var retired = await Http.PostAsync(
            admin.Client, $"/api/resources/{hampstead.Id}/retirement", new { reason = "Floor L3 closing for refurbishment" }, Ct);

        Assert.Equal(HttpStatusCode.OK, retired.StatusCode);
        var affected = Json.Array(await Json.ReadAsync(retired, Ct), "affectedBookings");
        Assert.Equal(previewIds, BookingReadBack.Ids(affected));
        Assert.Equal(2, affected.Count);
        Assert.Equal(affected.Count, Json.Property(preview, "totalCount").GetInt32());
    }
}
