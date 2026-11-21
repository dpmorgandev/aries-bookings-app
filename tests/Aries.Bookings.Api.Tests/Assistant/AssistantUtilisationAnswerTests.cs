using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// AGENT-5 (assistant C2, C6, C7): an admin's "which rooms were least used last week?" is answered from UTIL-1..3's own
/// queries. <c>get_utilisation</c> returns api-contract C8.7's rows, the same numbers <c>GET /api/utilisation</c> gives,
/// each with a <c>ref</c> <c>U1…</c>, and the turn cites each row as a <c>UtilisationRow</c> by its resource id;
/// <c>get_utilisation_insights</c> returns C8.7's insights, as <c>GET /api/utilisation/insights</c> does. Last week is
/// Mon 16 – Fri 20 Nov 2026; this class's database holds only its own rooms and no CON-4 window.
/// </summary>
public sealed class AssistantUtilisationAnswerTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 83;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly object Week = new { fromDate = "2026-11-16", toDate = "2026-11-20", type = "Room" };

    /// <summary>Two rooms of the test's own: the busy one booked Mon 10:00–12:00 for 3 of its 6 seats, the quiet one not at all.</summary>
    private async Task<(TestResource Busy, TestResource Quiet)> RoomsAsync(int n, string busyName, string quietName)
    {
        var busy = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), busyName, 6, null, Ct);
        var quiet = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n + 1), quietName, 4, null, Ct);
        var booker = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(factory, new TestBookingBuilder().WithId(BookingApi.Id(Class, n + 2)).OnResource(busy.Id)
            .From(new DateTimeOffset(2026, 11, 16, 10, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 16, 12, 0, 0, TimeSpan.Zero))
            .For(booker.Id).WithAttendees(3, 6).Build(), Ct);
        return (busy, quiet);
    }

    [Fact]
    [Trait("Rule", "AGENT-5")]
    [Trait("Rule", "UTIL-1")]
    public async Task An_admins_least_used_question_gets_the_REST_utilisation_rows_with_refs_and_cites_each_row()
    {
        var admin = await factory.SharedAdminAsync();
        var (busy, quiet) = await RoomsAsync(1, "Orchid", "Peony");
        factory.Model.Script(
            Turn.Call("resp_83_1", "call_83_1", "get_utilisation", Week),
            Turn.Text("resp_83_2", "Peony was least used [U2]."));

        var turn = await AssistantApi.AskAsync(admin.Client, "Which rooms were least used last week?", Ct);

        var items = AssistantApi.Items(factory.Model.ToolOutputFor("call_83_1"));
        var rest = await UtilisationApi.ReadAsync(admin.Client, UtilisationApi.Path("2026-11-16", "2026-11-20", "Room"), Ct);
        Assert.Equal(
            rest.Select(row => (row.ResourceId, row.Utilisation, row.BookedHours, row.AvailableHours, row.BookingCount)).OrderBy(row => row.ResourceId),
            items.Select(Row).OrderBy(row => row.ResourceId));
        Assert.Contains(busy.Id, items.Select(item => Json.Property(item, "resourceId").GetGuid()));
        Assert.Contains(quiet.Id, items.Select(item => Json.Property(item, "resourceId").GetGuid()));
        Assert.Equal(Enumerable.Range(1, items.Count).Select(n => $"U{n}"), items.Select(item => Json.String(item, "ref")));
        Assert.Equal(items.Select(item => Json.String(item, "ref")), turn.Citations.Select(citation => citation.Ref));
        Assert.All(turn.Citations, citation => Assert.Equal("UtilisationRow", citation.Kind));
        Assert.Equal(items.Select(item => Json.Property(item, "resourceId").GetGuid().ToString()), turn.Citations.Select(citation => citation.IdText));
        Assert.Contains(turn.Citations, citation => citation.Label!.Contains("Peony", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Rule", "AGENT-5")]
    [Trait("Rule", "UTIL-3")]
    public async Task An_admins_insights_question_gets_the_REST_insights_most_and_least_used()
    {
        var admin = await factory.SharedAdminAsync();
        await RoomsAsync(11, "Quince", "Rue");
        factory.Model.Script(
            Turn.Call("resp_83_3", "call_83_3", "get_utilisation_insights", Week),
            Turn.Text("resp_83_4", "Orchid led the week."));

        await AssistantApi.AskAsync(admin.Client, "What were the busiest and quietest rooms last week?", Ct);

        var output = factory.Model.ToolOutputFor("call_83_3");
        var rest = await UtilisationApi.ReadInsightsAsync(admin.Client, UtilisationApi.InsightsPath("2026-11-16", "2026-11-20", "Room"), Ct);
        Assert.Equal(rest.MostUsed.Select(row => row.ResourceId), Json.Array(output, "mostUsed").Select(row => Json.Property(row, "resourceId").GetGuid()));
        Assert.Equal(rest.LeastUsed.Select(row => row.ResourceId), Json.Array(output, "leastUsed").Select(row => Json.Property(row, "resourceId").GetGuid()));
        Assert.Equal(rest.PeakHours.Count, Json.Array(output, "peakHours").Count);
        Assert.Equal(rest.HalfEmpty.Select(row => row.ResourceId), Json.Array(output, "halfEmpty").Select(row => Json.Property(row, "resourceId").GetGuid()));
    }

    private static (Guid ResourceId, double? Utilisation, double BookedHours, double AvailableHours, int BookingCount) Row(JsonElement item)
    {
        var row = WireUtilisationRow.From(item);
        return (row.ResourceId, row.Utilisation, row.BookedHours, row.AvailableHours, row.BookingCount);
    }
}
