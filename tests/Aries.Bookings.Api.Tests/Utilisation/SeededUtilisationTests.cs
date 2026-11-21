using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Utilisation;

/// <summary>
/// DATA-2 and the node's acceptance line: on the seeded app (e2e C1's clock, Mon 23/11/2026 10:00 London) the past
/// bookings give non-zero utilisation for the last 4 full weeks, Mon 26/10 to Sun 22/11/2026. The numbers are literals
/// worked by hand from seed.json per data-model C9 (they agree with the design fixture's derived.json): rooms 220 open
/// hours (4 × 55), cars 672 (28 × 24). Reads only, so the class shares one seeded database.
/// </summary>
public sealed class SeededUtilisationTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private const string PriyaShah = "Priya Shah";
    private const string SamOkafor = "Sam Okafor";
    private const string From = "2026-10-26";
    private const string To = "2026-11-22";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid ResourceId(string name) => DesignSeed.Resource(name).Id;

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "UTIL-1")]
    public async Task Every_seeded_resource_has_a_non_zero_utilisation_over_the_last_4_weeks()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var rows = await UtilisationApi.ReadAsync(priya, UtilisationApi.Path(From, To), Ct);

        Assert.Equal(9, rows.Count);
        Assert.All(rows, row => Assert.True(row.Utilisation > 0, $"{row.ResourceName} reads {row.Utilisation} over the seeded 4 weeks."));
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "UTIL-4")]
    public async Task Board_Room_reads_122_5_of_220_hours_as_0_557_with_seats_0_269_over_63_bookings()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var rows = await UtilisationApi.ReadAsync(priya, UtilisationApi.Path(From, To, "Room"), Ct);

        UtilisationApi.AssertRow(
            Assert.Single(rows, row => row.ResourceId == ResourceId("Board Room")), ResourceId("Board Room"), "Board Room", "Room", 220, 122.5, 0.557, 0.269, 63);
        UtilisationApi.AssertRow(
            Assert.Single(rows, row => row.ResourceId == ResourceId("Focus Pod 1")), ResourceId("Focus Pod 1"), "Focus Pod 1", "Room", 220, 145, 0.659, 0.764, 95);
        UtilisationApi.AssertRow(
            Assert.Single(rows, row => row.ResourceId == ResourceId("Hampstead")), ResourceId("Hampstead"), "Hampstead", "Room", 220, 16, 0.073, 0.703, 16);
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "UTIL-1")]
    public async Task The_van_reads_8_of_672_hours_as_0_012()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var rows = await UtilisationApi.ReadAsync(priya, UtilisationApi.Path(From, To, "Car"), Ct);

        Assert.Equal(3, rows.Count);
        UtilisationApi.AssertRow(Assert.Single(rows, row => row.ResourceId == ResourceId("Van")), ResourceId("Van"), "Van", "Car", 672, 8, 0.012, 0.667, 1);
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "UTIL-3")]
    [Trait("Rule", "UTIL-4")]
    public async Task Room_insights_rank_the_pods_first_Hampstead_last_and_Board_Room_as_half_empty()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var insights = await UtilisationApi.ReadInsightsAsync(priya, UtilisationApi.InsightsPath(From, To, "Room"), Ct);

        Assert.Equal(
            ["Focus Pod 1", "Focus Pod 2", "Board Room", "Thames", "Kew"], insights.MostUsed.Select(row => row.ResourceName));
        Assert.Equal(
            ["Hampstead", "Kew", "Thames", "Board Room", "Focus Pod 2"], insights.LeastUsed.Select(row => row.ResourceName));
        Assert.Equal(["Board Room"], insights.HalfEmpty.Select(row => row.ResourceName));
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "UTIL-3")]
    public async Task Room_peak_hours_top_out_at_Thursday_11_00_with_16_75_booked_hours()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var insights = await UtilisationApi.ReadInsightsAsync(priya, UtilisationApi.InsightsPath(From, To, "Room"), Ct);

        var peak = insights.PeakHours.MaxBy(hour => hour.BookedHours);
        Assert.Equal(new WirePeakHour(4, 11, 16.75), peak);
        Assert.Equal(55, insights.PeakHours.Count(hour => hour.BookedHours > 0));
    }

    /// <summary>
    /// UTIL-4's nudge on the seeded app as derived.json's <c>nudge</c> shows it: Sam searches rooms for 2 on 24/11/2026
    /// 10:00–11:00; Focus Pod 1 is booked then, so Board Room's smaller free room is Focus Pod 2.
    /// </summary>
    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Rule", "UTIL-4")]
    public async Task Sam_searching_rooms_for_2_tomorrow_10_00_is_nudged_from_Board_Room_to_Focus_Pod_2()
    {
        var sam = await factory.SignedInAsAsync(SamOkafor);

        var response = await sam.GetAsync(
            "/api/availability?type=Room&start=2026-11-24T10:00:00Z&end=2026-11-24T11:00:00Z&attendees=2", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await Json.ReadAsync(response, Ct)).EnumerateArray().ToList();
        var board = Assert.Single(results, result => Json.Property(Json.Property(result, "resource"), "id").GetGuid() == ResourceId("Board Room"));
        var smaller = Json.Property(board, "smallerAlternative");
        Assert.Equal(JsonValueKind.Object, smaller.ValueKind);
        Assert.Equal(ResourceId("Focus Pod 2"), Json.Property(smaller, "id").GetGuid());
        Assert.Equal("Focus Pod 2", Json.String(smaller, "name"));
        Assert.Equal(2, Json.Property(smaller, "seats").GetInt32());
    }
}
