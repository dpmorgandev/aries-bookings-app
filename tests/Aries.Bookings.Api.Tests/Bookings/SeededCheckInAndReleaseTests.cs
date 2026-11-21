using System.Globalization;
using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// BOOK-7 on the seeded app as e2e C1 runs it (data-model C10, api-contract C8.6.1.4, C9 amendment AC): seed.json's
/// Released bookings 770 and 771 read back as <c>status: Cancelled</c> with <c>releasedAt</c> the seed's release instant
/// (its <c>booking.released</c> entry's <c>occurredAt</c>) and no cancellation fields, in the booking and in the list
/// (BOOK-6); and Sam Okafor's seeded booking 838 (Focus Pod 1, 10:15, a quarter after seed.json's <c>now</c>) can be
/// checked in at <c>now</c>, the window's first instant. Expected values come from <see cref="DesignSeed"/>.
/// </summary>
public sealed class SeededCheckInAndReleaseTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private const string PriyaShah = "Priya Shah";
    private const string MayaChen = "Maya Chen";
    private const string SamOkafor = "Sam Okafor";

    private static readonly Guid Released770 = new("00000000-0000-4000-8000-400000000770");
    private static readonly Guid Released771 = new("00000000-0000-4000-8000-400000000771");
    private static readonly Guid SamsInterviewPrep838 = new("00000000-0000-4000-8000-400000000838");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>The instant the seed released <paramref name="bookingId"/>: its one <c>booking.released</c> entry in seed.json.</summary>
    private static string SeedReleaseInstant(Guid bookingId) =>
        DesignSeed.ActivityEntries.Single(entry => entry.Action == "booking.released" && entry.EntityId == bookingId).OccurredAt;

    private static void AssertReleased(JsonElement booking, Guid id)
    {
        Assert.All(BookingReadBack.BookingFields, field => Assert.True(Json.Has(booking, field), $"A Booking carries '{field}' (api-contract C9): {booking}."));
        var seeded = DesignSeed.Booking(id);
        Assert.Equal("Released", seeded.Status);
        Assert.Equal(id, Json.Property(booking, "id").GetGuid());
        Assert.Equal("Cancelled", Json.String(booking, "status"));
        Assert.Equal(seeded.Start, Json.String(booking, "start"));
        Assert.Equal(seeded.Title, Json.String(booking, "title"));
        Assert.Equal(SeedReleaseInstant(id), Json.String(booking, "releasedAt"));
        Assert.Null(Json.String(booking, "cancelledAt"));
        Assert.Equal(JsonValueKind.Null, Json.Property(booking, "cancelledBy").ValueKind);
        Assert.Null(Json.String(booking, "cancelReason"));
        Assert.Null(Json.String(booking, "checkedInAt"));
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "DATA-2")]
    public async Task Seeded_released_booking_770_reads_Cancelled_with_releasedAt_the_seeds_release_instant()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var response = await priya.GetAsync($"/api/bookings/{Released770}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertReleased(await Json.ReadAsync(response, Ct), Released770);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "DATA-2")]
    public async Task Seeded_released_booking_771_reads_Cancelled_with_releasedAt_the_seeds_release_instant()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var response = await priya.GetAsync($"/api/bookings/{Released771}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertReleased(await Json.ReadAsync(response, Ct), Released771);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "BOOK-6")]
    public async Task The_owners_list_shows_the_released_booking_as_Cancelled_with_releasedAt()
    {
        var maya = await factory.SignedInAsAsync(MayaChen);
        Assert.Equal(MayaChen, DesignSeed.User(DesignSeed.Booking(Released770).ForUserId!.Value).Name);

        var listed = await DesignSeedApiFactory.AllPagesAsync(maya, "/api/bookings?status=Cancelled&from=2026-11-20&to=2026-11-20", Ct);

        var item = Assert.Single(listed, row => Json.Property(row, "id").GetGuid() == Released770);
        AssertReleased(item, Released770);
    }

    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "DATA-2")]
    public async Task Sam_checks_in_to_seeded_booking_838_at_the_seeds_now_15_minutes_before_its_start_200()
    {
        var seeded = DesignSeed.Booking(SamsInterviewPrep838);
        Assert.Equal(SamOkafor, DesignSeed.User(seeded.ForUserId!.Value).Name);
        Assert.Equal(DesignSeed.Now.AddMinutes(15), seeded.StartsAt);
        var sam = await factory.SignedInAsAsync(SamOkafor);

        var response = await sam.SendAsync(new HttpRequestMessage(HttpMethod.Post, $"/api/bookings/{SamsInterviewPrep838}/check-in"), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(
            DesignSeed.Now.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
            Json.String(body, "checkedInAt"));
        Assert.Equal("Active", Json.String(body, "status"));
        Assert.Null(Json.String(body, "releasedAt"));
    }

    /// <summary>
    /// C8.6.1.3 as amended 2026-11-21: the job never runs at host start-up, and a booking that has ended is history, never
    /// released. The seeded app starts with every past <c>Confirmed</c> room booking never checked in (seed.json has no
    /// <c>checkedInAt</c>); the latest of them to end still reads <c>Confirmed</c> after start-up and after one run at
    /// seed.json's <c>now</c>, and the seed's Released count and that booking's entries are unchanged. This class never
    /// moves <see cref="DesignSeedApiFactory.DesignClock"/>, so the one run is invoked directly, as the job would.
    /// </summary>
    [Fact]
    [Trait("Rule", "BOOK-7")]
    [Trait("Rule", "DATA-2")]
    public async Task Host_start_and_one_run_release_no_seeded_booking_that_has_ended()
    {
        var ended = DesignSeed.Bookings
            .Where(booking => booking.Kind == "Booking" && booking.Status == "Confirmed"
                && DesignSeed.Resource(booking.ResourceId).TypeCode == "Room" && booking.EndsAt <= DesignSeed.Now)
            .MaxBy(booking => booking.EndsAt);
        Assert.NotNull(ended);
        var seededReleased = DesignSeed.Bookings.Count(booking => booking.Status == "Released");
        var seededEntries = DesignSeed.ActivityEntries.Count(entry => entry.EntityId == ended.Id);
        var owner = await factory.SignedInAsAsync(DesignSeed.User(ended.ForUserId!.Value).Name);

        await AssertStillConfirmedAsync(owner, ended, seededReleased, seededEntries, "after host start-up");

        IReadOnlyList<Guid> released;
        using (var scope = factory.Services.CreateScope())
        {
            var run = await scope.ServiceProvider.GetRequiredService<IBookingService>().ReleaseDueAsync(Actor.System, Ct);
            Assert.True(run.IsSuccess);
            released = run.Value;
        }

        Assert.Empty(released);
        await AssertStillConfirmedAsync(owner, ended, seededReleased, seededEntries, "after one run");
    }

    private async Task AssertStillConfirmedAsync(HttpClient owner, SeedBookingRow ended, int seededReleased, int seededEntries, string when)
    {
        Assert.True(await BookingRows.StatusAsync(factory, ended.Id, Ct) == "Confirmed", $"Seeded booking {ended.Id} (ended {ended.End}) was touched {when}.");
        var response = await owner.GetAsync($"/api/bookings/{ended.Id}", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal("Active", Json.String(body, "status"));
        Assert.Null(Json.String(body, "releasedAt"));
        Assert.Null(Json.String(body, "checkedInAt"));
        Assert.Equal(seededReleased, await BookingRows.CountWithStatusAsync(factory, "Released", Ct));
        Assert.Equal(seededEntries, (await AuditRows.ForEntityAsync(factory, ended.Id, Ct)).Count);
    }
}
