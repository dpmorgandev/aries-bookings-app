using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Bug 3, item 8 (AGENT-1, AGENT-5; assistant C4, C2 <c>search_activity</c>, C7.2), with the scripted model of C12,
/// never OpenAI. "Last week" is the previous Monday to Sunday in Europe/London, and the instructions the model gets
/// name that window, so it never reads the current week as last week. A Member's activity search that the use case
/// narrowed to their own entries says so to the model. A citation marker with no row behind it never reaches the
/// reply as it was written (the instructions' own example, <c>[U1]</c>, was being copied into replies that cited
/// nothing). The app's clock is Tue 24/11/2026 09:00 (GMT): last week is Mon 16/11/2026 to Sun 22/11/2026.
/// </summary>
public sealed class AssistantWordsTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 95;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>The narrowing words: AUDIT-2's own refusal already says "You can read only your own activity".</summary>
    private const string OnlyYourOwn = "only your own activity";

    private static object Filters(Guid? userId, Guid roomId) => new
    {
        userId,
        entityType = (string?)null,
        entityId = roomId,
        action = (string?)null,
        channel = (string?)null,
        fromDate = "2026-11-16",
        toDate = "2026-11-22",
    };

    /// <summary>A cancelled booking of <paramref name="booker"/>'s on the room, last week, and its entry.</summary>
    private async Task CancellationAsync(int n, Guid roomId, Guid booker, DateTimeOffset at, string reason)
    {
        var booking = new TestBookingBuilder().WithId(BookingApi.Id(Class, n)).OnResource(roomId)
            .From(at.AddDays(2), at.AddDays(2).AddHours(1)).For(booker).Cancelled(booker, at, reason).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        await AuditEntryRows.InsertAsync(factory, new AuditEntryRow(
            at, booker, null, "Ui", "booking.cancelled", "Booking", booking.Id, roomId, [("status", "Confirmed", "Cancelled")], reason), Ct);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AGENT-5")]
    public async Task The_instructions_name_last_week_as_Monday_16_to_Sunday_22_November_2026()
    {
        var member = await factory.SharedMemberAsync();
        factory.Model.Script(Turn.Text("resp_95_1", "Sure."));

        await AssistantApi.AskAsync(member.Client, "What did I book last week?", Ct);

        var instructions = Assert.Single(factory.Model.Requests).Instructions;
        LastWeekWords.AssertWindow(instructions, new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 22));
    }

    [Fact]
    [Trait("Rule", "AGENT-5")]
    [Trait("Rule", "AUDIT-2")]
    public async Task A_members_activity_search_narrowed_to_their_own_entries_tells_the_model_so()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 1), "Wisteria", 6, null, Ct);
        var colleague = await BookingApi.InsertMemberAsync(factory, Ct);
        await CancellationAsync(2, room.Id, member.User.Id, new DateTimeOffset(2026, 11, 17, 10, 0, 0, TimeSpan.Zero), "Off sick");
        await CancellationAsync(3, room.Id, colleague.Id, new DateTimeOffset(2026, 11, 18, 10, 0, 0, TimeSpan.Zero), "Moved online");
        factory.Model.Script(
            Turn.Call("resp_95_2", "call_95_2", "search_activity", Filters(null, room.Id)),
            Turn.Text("resp_95_3", "One cancellation [A1]."));

        await AssistantApi.AskAsync(member.Client, "Who cancelled bookings on Wisteria last week?", Ct);

        var output = factory.Model.ToolOutputFor("call_95_2").GetRawText();
        Assert.Contains(OnlyYourOwn, output, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Rule", "AGENT-5")]
    [Trait("Rule", "AUDIT-2")]
    public async Task An_admins_activity_search_is_not_narrowed_and_says_nothing_about_only_their_own()
    {
        var admin = await factory.SharedAdminAsync();
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 11), "Xylosma", 6, null, Ct);
        var booker = await BookingApi.InsertMemberAsync(factory, Ct);
        await CancellationAsync(12, room.Id, booker.Id, new DateTimeOffset(2026, 11, 19, 10, 0, 0, TimeSpan.Zero), "Client postponed");
        factory.Model.Script(
            Turn.Call("resp_95_4", "call_95_4", "search_activity", Filters(null, room.Id)),
            Turn.Text("resp_95_5", "One cancellation [A1]."));

        await AssistantApi.AskAsync(admin.Client, "Who cancelled bookings on Xylosma last week?", Ct);

        var output = factory.Model.ToolOutputFor("call_95_4").GetRawText();
        Assert.DoesNotContain(OnlyYourOwn, output, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Rule", "AGENT-5")]
    public async Task A_reply_citing_U1_when_no_tool_gave_a_row_is_not_sent_with_the_marker()
    {
        var admin = await factory.SharedAdminAsync();
        factory.Model.Script(Turn.Text("resp_95_6", "The Board Room was least used last month [U1]."));

        var turn = await AssistantApi.AskAsync(admin.Client, "Which rooms were least used last month?", Ct);

        Assert.Empty(turn.Citations);
        Assert.DoesNotContain("[U1]", turn.Reply, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Rule", "AGENT-5")]
    public async Task A_reply_keeps_a_marker_the_tool_gave_and_loses_one_no_row_is_behind()
    {
        var admin = await factory.SharedAdminAsync();
        await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 21), "Yarrow", 6, null, Ct);
        factory.Model.Script(
            Turn.Call("resp_95_7", "call_95_7", "get_utilisation", new { fromDate = "2026-11-16", toDate = "2026-11-20", type = "Room" }),
            Turn.Text("resp_95_8", "Yarrow sat empty [U1], like last year [U97]."));

        var turn = await AssistantApi.AskAsync(admin.Client, "Which rooms were least used last week?", Ct);

        Assert.Contains(turn.Citations, citation => citation.Ref == "U1");
        Assert.DoesNotContain(turn.Citations, citation => citation.Ref == "U97");
        Assert.Contains("[U1]", turn.Reply, StringComparison.Ordinal);
        Assert.DoesNotContain("[U97]", turn.Reply, StringComparison.Ordinal);
    }
}

/// <summary>
/// Bug 3, item 8 at the edge of the London day (AGENT-1, AGENT-5; assistant C4): the app's clock is Sun 13/06/2027
/// 23:30Z, which is Mon 14/06/2027 00:30 in British Summer Time. Last week is London's: Mon 07/06/2027 to Sun
/// 13/06/2027, not the week before UTC's Sunday (31/05 to 06/06).
/// </summary>
public sealed class AssistantLastWeekAtLondonMidnightTests(MondayAfterLondonMidnightAssistantApiFactory factory)
    : IClassFixture<MondayAfterLondonMidnightAssistantApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AGENT-5")]
    public async Task Just_after_midnight_on_a_summer_Monday_the_instructions_name_last_week_as_London_s_7_to_13_June_2027()
    {
        var member = await factory.SharedMemberAsync();
        factory.Model.Script(Turn.Text("resp_95_9", "Sure."));

        await AssistantApi.AskAsync(member.Client, "Which rooms did I book last week?", Ct);

        var instructions = Assert.Single(factory.Model.Requests).Instructions;
        LastWeekWords.AssertWindow(instructions, new DateOnly(2027, 6, 7), new DateOnly(2027, 6, 13));
    }
}

/// <summary>The assistant app with its clock at Sun 13/06/2027 23:30Z (Mon 14/06/2027 00:30 BST).</summary>
public sealed class MondayAfterLondonMidnightAssistantApiFactory(PostgresFixture postgres) : AssistantApiFactory(postgres)
{
    public static readonly DateTimeOffset MondayAfterMidnight = new(2027, 6, 13, 23, 30, 0, TimeSpan.Zero);

    public FakeTimeProvider MondayClock { get; } = new(MondayAfterMidnight);

    protected override void ConfigureExtraTestServices(IServiceCollection services)
    {
        base.ConfigureExtraTestServices(services);
        services.RemoveAll<TimeProvider>();
        services.AddSingleton<TimeProvider>(MondayClock);
    }
}

/// <summary>Where the instructions name last week: the line that says "last week" gives its Monday and its Sunday.</summary>
internal static class LastWeekWords
{
    /// <summary>A date as the instructions may write it: the tools' <c>YYYY-MM-DD</c> or UX-1's <c>dd/mm/yyyy</c>.</summary>
    private static bool Names(string line, DateOnly date) =>
        line.Contains(date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)
        || line.Contains(date.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);

    public static void AssertWindow(string instructions, DateOnly monday, DateOnly sunday)
    {
        var lines = instructions.Split('\n').Where(line => line.Contains("last week", StringComparison.OrdinalIgnoreCase)).ToList();
        Assert.True(lines.Count > 0, $"The instructions never say what last week is (assistant C4):\n{instructions}");
        Assert.True(
            lines.Any(line => Names(line, monday) && Names(line, sunday)),
            $"No line naming last week gives Monday {monday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)} "
            + $"and Sunday {sunday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)}:\n{string.Join('\n', lines)}");
    }
}
