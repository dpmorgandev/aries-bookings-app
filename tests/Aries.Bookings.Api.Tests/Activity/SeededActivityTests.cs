using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Activity;

/// <summary>
/// Finding F6/1 (DATA-2, AUDIT-2, API-4; data-model C10, api-contract C8.8): the seeded app as e2e C1 runs it
/// (<c>Seed:Enabled=true</c>, the clock at 2026-11-23T10:00:00Z, Monday 23/11/2026 10:00 London, GMT) holds seed.json's
/// whole <c>activity</c>, in its order: catering orders, the user deactivation, the releases and the Ui and on-behalf
/// rows included. On this clock the seed's whole-week shift is zero, so the instants are seed.json's own. Reads only:
/// the class shares one freshly seeded database. Long lists come from <c>docs/design/fixture/seed.json</c>
/// (<see cref="DesignSeed"/>); the named values are pinned literally.
/// </summary>
public sealed class SeededActivityTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private const string PriyaShah = "Priya Shah";
    private const string SamOkafor = "Sam Okafor";

    private static readonly Guid Priya = new("00000000-0000-4000-8000-100000000001");
    private static readonly Guid JordanLee = new("00000000-0000-4000-8000-100000000004");
    private static readonly Guid LucyEvans = new("00000000-0000-4000-8000-100000000008");
    private static readonly Guid SandwichPlatterOrder = new("00000000-0000-4000-8000-600000000052");
    private static readonly Guid BoardMeeting = new("00000000-0000-4000-8000-400000000820");
    private static readonly Guid Released770 = new("00000000-0000-4000-8000-400000000770");
    private static readonly Guid Released771 = new("00000000-0000-4000-8000-400000000771");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Query(string filters) => $"{ActivityApi.Path}?{filters}";

    /// <summary>Every entry of <c>GET {path}</c>, page by page at pageSize 100, each page's ids as listed.</summary>
    private static async Task<(IReadOnlyList<long> Ids, int TotalCount)> AllIdsAsync(HttpClient client, string path)
    {
        var ids = new List<long>();
        var separator = path.Contains('?') ? '&' : '?';
        var first = await ActivityApi.ReadAsync(client, $"{path}{separator}page=1&pageSize=100", Ct);
        ids.AddRange(first.Items.Select(entry => entry.Id));
        var pages = (first.TotalCount + 99) / 100;
        for (var page = 2; page <= pages; page++)
        {
            var next = await ActivityApi.ReadAsync(client, $"{path}{separator}page={page}&pageSize=100", Ct);
            Assert.Equal(page, next.Page);
            Assert.Equal(first.TotalCount, next.TotalCount);
            ids.AddRange(next.Items.Select(entry => entry.Id));
        }

        return (ids, first.TotalCount);
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_1_Priyas_first_page_totals_969_and_opens_with_her_Sandwich_platter_order_then_booking_820_for_Jordan_Lee_on_Ui()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var page = await ActivityApi.ReadAsync(priya, ActivityApi.Path, Ct);

        Assert.Equal(969, page.TotalCount);
        Assert.Equal(1, page.Page);
        Assert.Equal(25, page.PageSize);
        Assert.Equal(25, page.Items.Count);

        var ordered = page.Items[0];
        Assert.Equal("catering.ordered", ordered.Action);
        Assert.Equal("CateringOrder", ordered.EntityType);
        Assert.Equal(SandwichPlatterOrder, ordered.EntityId);
        Assert.Equal(Priya, ordered.ActorId);
        Assert.Equal(PriyaShah, ordered.ActorName);
        Assert.Equal("Ui", ordered.Channel);
        Assert.Equal("2026-11-23T09:30:00Z", ordered.At);
        Assert.NotNull(ordered.EntityLabel);
        Assert.Contains("Sandwich platter", ordered.EntityLabel, StringComparison.Ordinal);

        var created = page.Items[1];
        Assert.Equal("booking.created", created.Action);
        Assert.Equal("Booking", created.EntityType);
        Assert.Equal(BoardMeeting, created.EntityId);
        Assert.Equal(Priya, created.ActorId);
        Assert.Equal(PriyaShah, created.ActorName);
        Assert.Equal(JordanLee, created.OnBehalfOfId);
        Assert.Equal("Jordan Lee", created.OnBehalfOfName);
        Assert.Equal("Ui", created.Channel);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_2_Filtering_by_Priyas_userId_totals_151_as_seed_json_has_her_as_actor_or_on_whose_behalf()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var expected = DesignSeed.ActivityEntries.Count(entry => entry.ActorUserId == Priya || entry.OnBehalfOfUserId == Priya);

        var page = await ActivityApi.ReadAsync(priya, Query($"userId={Priya}"), Ct);

        Assert.Equal(151, expected);
        Assert.Equal(151, page.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_2_Sam_Okafor_reading_his_own_activity_totals_135_as_seed_json_has_him_as_actor_or_on_whose_behalf()
    {
        var sam = await factory.SignedInAsAsync(SamOkafor);
        var samId = DesignSeed.User(SamOkafor).Id;
        var expected = DesignSeed.ActivityEntries.Count(entry => entry.ActorUserId == samId || entry.OnBehalfOfUserId == samId);

        var page = await ActivityApi.ReadAsync(sam, ActivityApi.Path, Ct);

        Assert.Equal(135, expected);
        Assert.Equal(135, page.TotalCount);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_2_Action_user_deactivated_lists_exactly_one_User_entry_for_Lucy_Evans()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var page = await ActivityApi.ReadAsync(priya, Query("action=user.deactivated"), Ct);

        Assert.Equal(1, page.TotalCount);
        var deactivated = Assert.Single(page.Items);
        Assert.Equal("user.deactivated", deactivated.Action);
        Assert.Equal("User", deactivated.EntityType);
        Assert.Equal(LucyEvans, deactivated.EntityId);
        Assert.Equal(DesignSeed.User("Lucy Evans").Id, deactivated.EntityId);
        Assert.Equal("Lucy Evans", deactivated.EntityLabel);
    }

    [Fact]
    [Trait("Rule", "AUDIT-2")]
    [Trait("Rule", "API-4")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_2_The_ids_read_newest_first_across_every_page_are_seed_jsons_activity_ids_in_reverse()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var expected = DesignSeed.ActivityEntries.Select(entry => entry.Id).Reverse().ToList();

        var (ids, totalCount) = await AllIdsAsync(priya, ActivityApi.Path);

        Assert.Equal(969, expected.Count);
        Assert.Equal(expected.Count, totalCount);
        Assert.Equal(expected, ids);
    }

    [Fact]
    [Trait("Rule", "DATA-2")]
    [Trait("Finding", "F6/1")]
    public async Task F6_1_3_Action_booking_released_lists_the_System_releases_of_770_and_771_not_checked_in_within_15_min()
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var page = await ActivityApi.ReadAsync(priya, Query("action=booking.released"), Ct);

        Assert.Equal(2, page.TotalCount);
        Assert.Equal([Released771, Released770], page.Items.Select(entry => entry.EntityId));
        Assert.All(page.Items, entry =>
        {
            Assert.Equal("booking.released", entry.Action);
            Assert.Equal("Booking", entry.EntityType);
            Assert.Equal("System", entry.Channel);
            Assert.Equal("Not checked in within 15 min", entry.Reason);
        });
        Assert.Equal("2026-11-20T16:00:00Z", page.Items[0].At);
        Assert.Equal("2026-11-20T10:30:00Z", page.Items[1].At);
    }
}
