using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/4 (CON-4, CON-10; api-contract C8.5 as changed 2026-11-20, David):
/// <c>GET /api/resource-types/{type}/rules?start=&amp;end=</c>. With a slot the CON-4 item also carries
/// <c>outside</c>, the domain's own CON-4 check of <c>[start, end)</c> against the type's default window (open days,
/// Europe/London), and <c>opens</c> and <c>closes</c> (<c>HH:mm</c> London) of the start's London day, both null when
/// that day is closed. Every other item stays <c>{ruleId, text}</c>. With no slot every item is <c>{ruleId, text}</c>;
/// one of start and end alone is 400 naming the missing one. The Room defaults are data-model C10's (4 h, 60 days,
/// Mon–Fri 08:00–19:00), inserted by SQL; nothing here writes.
/// </summary>
public sealed class TypeRulesSlotEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string OfficeHoursText = "Mon–Fri 08:00–19:00";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<WireRuleText> RoomVerdictAsync(string start, string end)
    {
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        return await ConstraintApi.ReadTypeWindowVerdictAsync(member.Client, "Room", start, end, Ct);
    }

    /// <summary>F5-4.1: Tue 24/11/2026 London 18:00–20:00 runs past 19:00, so CON-4 says outside, open 08:00–19:00.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Rule", "CON-10")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_1_Tuesday_18_00_to_20_00_is_outside_the_Room_window_which_opens_08_00_and_closes_19_00()
    {
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var items = await ConstraintApi.ReadRuleItemsAsync(
            member.Client, ConstraintApi.TypeRulesPath("Room", "2026-11-24T18:00:00Z", "2026-11-24T20:00:00Z"), Ct);

        Assert.Equal(
            [("CON-1", "Max 4 h"), ("CON-3", "Book up to 60 days ahead"), ("CON-4", OfficeHoursText)],
            items.Select(item => (item.RuleId, item.Text)));
        Assert.All(
            items.Where(item => item.RuleId != "CON-4"),
            item => Assert.Equal(["ruleId", "text"], item.Fields.Order(StringComparer.Ordinal)));
        ConstraintApi.AssertWindowVerdict(Assert.Single(items, item => item.RuleId == "CON-4"), outside: true, opens: "08:00", closes: "19:00");
    }

    /// <summary>F5-4.2: Sat 28/11/2026 London 10:00–11:00 is on a closed day: outside, opens and closes null.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_2_Saturday_10_00_to_11_00_is_outside_on_a_closed_day_with_opens_and_closes_null()
    {
        var con4 = await RoomVerdictAsync("2026-11-28T10:00:00Z", "2026-11-28T11:00:00Z");

        Assert.Equal(OfficeHoursText, con4.Text);
        ConstraintApi.AssertWindowVerdict(con4, outside: true, opens: null, closes: null);
    }

    /// <summary>F5-4.2: Tue 24/11/2026 London 10:00–11:00 is inside, open 08:00–19:00.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_2_Tuesday_10_00_to_11_00_is_inside_the_Room_window_open_08_00_to_19_00()
    {
        var con4 = await RoomVerdictAsync("2026-11-24T10:00:00Z", "2026-11-24T11:00:00Z");

        ConstraintApi.AssertWindowVerdict(con4, outside: false, opens: "08:00", closes: "19:00");
    }

    /// <summary>F5-4.3: in BST, 08:00–09:00 UTC on Tue 22/06/2027 is London 09:00–10:00, inside; opens and closes stay London times.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_3_In_BST_08_00_to_09_00_UTC_is_London_09_00_to_10_00_and_inside()
    {
        var con4 = await RoomVerdictAsync("2027-06-22T08:00:00Z", "2027-06-22T09:00:00Z");

        ConstraintApi.AssertWindowVerdict(con4, outside: false, opens: "08:00", closes: "19:00");
    }

    /// <summary>F5-4.3: in BST, 06:30–07:30 UTC on Tue 22/06/2027 is London 07:30–08:30, starting before opening: outside.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_3_In_BST_06_30_to_07_30_UTC_is_London_07_30_to_08_30_and_outside()
    {
        var con4 = await RoomVerdictAsync("2027-06-22T06:30:00Z", "2027-06-22T07:30:00Z");

        ConstraintApi.AssertWindowVerdict(con4, outside: true, opens: "08:00", closes: "19:00");
    }

    /// <summary>F5-4.4: against the seed window, Tue 18:00 to Wed 01:00 London crosses closing and midnight: outside.</summary>
    [Fact]
    [Trait("Rule", "CON-4")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_4_Tuesday_18_00_to_Wednesday_01_00_against_Mon_Fri_08_00_to_19_00_is_outside()
    {
        var con4 = await RoomVerdictAsync("2026-11-24T18:00:00Z", "2026-11-25T01:00:00Z");

        Assert.True(con4.Outside, $"The CON-4 item says outside: {con4}.");
    }

    /// <summary>
    /// F5-4.5: with no query every item is exactly <c>{ruleId, text}</c>, as before; with <c>start</c> alone it is 400
    /// <c>application/problem+json</c> whose <c>errors{}</c> keys are exactly <c>end</c> (lesson F3/13).
    /// </summary>
    [Fact]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "API-3")]
    [Trait("Finding", "F5/4")]
    public async Task F5_4_5_With_no_slot_each_item_is_exactly_ruleId_and_text_and_start_alone_is_400_naming_end()
    {
        var member = await factory.SharedMemberAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);

        var plain = await ConstraintApi.ReadRuleItemsAsync(member.Client, ConstraintApi.TypeRulesPath("Room"), Ct);
        var startAlone = await member.Client.GetAsync(ConstraintApi.TypeRulesPath("Room") + "?start=2026-11-24T18:00:00Z", Ct);

        Assert.NotEmpty(plain);
        Assert.All(plain, item => Assert.Equal(["ruleId", "text"], item.Fields.Order(StringComparer.Ordinal)));
        var errors = await Problem.AssertValidationAsync(startAlone, Ct);
        Problem.AssertKeys(errors, "end");
    }
}
