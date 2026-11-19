using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// Finding F4/1, F4-1.2 (BOOK-1, BOOK-9 on the seeded app): Thames tomorrow 14:00–15:00 is the seed's taken slot
/// (data-model C10's double-booking demo, e2e C2's clash-alternative journey). Its own class and database: on a seed
/// without that booking the request would be written.
/// </summary>
public sealed class SeededClashTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-9")]
    [Trait("Rule", "DATA-2")]
    public async Task Booking_the_seeds_taken_Thames_slot_tomorrow_is_409_BOOK_1_naming_the_seed_slot_with_alternatives()
    {
        var clash = DesignSeed.Variant("clash-409");
        var variant = Json.Property(clash, "request");
        var thames = DesignSeed.Resource("Thames");
        var start = Json.String(variant, "start")!;
        var end = Json.String(variant, "end")!;
        var taken = Assert.Single(DesignSeed.Bookings, row =>
            row.ResourceId == thames.Id && row.IsActive && row.Start == start && row.End == end);
        var sam = await factory.SignedInAsAsync("Sam Okafor");
        var rowsBefore = await BookingRows.CountOnResourceAsync(factory, thames.Id, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(
            sam,
            "/api/bookings",
            BookingApi.CreateBody(thames.Id, start, end, Json.Property(variant, "attendees").GetInt32(), Json.String(variant, "title")!),
            Ct,
            "seeded-clash-thames-0001");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Problem.AssertWords(problem, SignedWords.ResourceAlreadyBookedTitle, Json.String(Json.Property(clash, "problem"), "detail")!);
        Assert.Equal((taken.Start, taken.End), BookingApi.Conflict(problem));
        Assert.NotEmpty(BookingApi.Alternatives(problem));
        Assert.Equal(DesignSeed.Bookings.Count(row => row.ResourceId == thames.Id), rowsBefore);
        Assert.Equal(rowsBefore, await BookingRows.CountOnResourceAsync(factory, thames.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }
}
