using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// Finding F4/1, F4-1.4 (RES-5 on the seeded app): Priya Shah's block preview on Board Room, Tuesday 24/11/2026
/// 13:00–16:00, with <c>cancelClashes: false</c>, meets the seed's Supplier meeting and writes nothing. Its own class
/// and database: on a seed without that booking the block would be written.
/// </summary>
public sealed class SeededBlockClashTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private const string Start = "2026-11-24T13:00:00Z";
    private const string End = "2026-11-24T16:00:00Z";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "DATA-2")]
    public async Task Priya_Shahs_Board_Room_block_over_the_seeds_Supplier_meeting_without_cancelClashes_is_409_BOOK_1_and_writes_nothing()
    {
        var boardRoom = DesignSeed.Resource("Board Room");
        var reason = Json.String(Json.Property(DesignSeed.Variant("block-res5"), "request"), "reason")!;
        var from = DateTimeOffset.Parse(Start, System.Globalization.CultureInfo.InvariantCulture);
        var to = DateTimeOffset.Parse(End, System.Globalization.CultureInfo.InvariantCulture);
        var clashing = DesignSeed.Bookings
            .Where(row => row.ResourceId == boardRoom.Id && row.IsActive && row.StartsAt < to && row.EndsAt > from)
            .OrderBy(row => row.StartsAt)
            .ToList();
        var supplierMeeting = clashing[0];
        var priya = await factory.SignedInAsAsync("Priya Shah");
        var rowsBefore = await BookingRows.CountOnResourceAsync(factory, boardRoom.Id, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(
            priya,
            $"/api/resources/{boardRoom.Id}/blocks",
            BookingApi.BlockBody(Start, End, reason, cancelClashes: false),
            Ct,
            "seeded-block-board-room-0001");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Problem.AssertWords(
            problem,
            SignedWords.BlockClashTitle,
            clashing.Count == 1
                ? SignedWords.OneBookingClashesWithBlock(boardRoom.Name)
                : SignedWords.BookingsClashWithBlock(clashing.Count, boardRoom.Name));
        var listed = Json.Array(problem, "clashingBookings");
        Assert.Equal(clashing.Select(row => row.Id).Order(), BookingReadBack.Ids(listed).Order());
        var first = listed[0];
        Assert.Equal(supplierMeeting.Id, Json.Property(first, "id").GetGuid());
        Assert.Equal(supplierMeeting.Title, Json.String(first, "title"));
        Assert.Equal(supplierMeeting.Start, Json.String(first, "start"));
        Assert.Equal(supplierMeeting.End, Json.String(first, "end"));
        Assert.Equal(supplierMeeting.MadeByUserId, Json.Property(Json.Property(first, "bookedBy"), "id").GetGuid());
        Assert.Equal(("Supplier meeting", DesignSeed.User("Priya Shah").Id), (supplierMeeting.Title, supplierMeeting.MadeByUserId));
        Assert.Equal(DesignSeed.Bookings.Count(row => row.ResourceId == boardRoom.Id), rowsBefore);
        Assert.Equal(rowsBefore, await BookingRows.CountOnResourceAsync(factory, boardRoom.Id, Ct));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, supplierMeeting.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }
}
