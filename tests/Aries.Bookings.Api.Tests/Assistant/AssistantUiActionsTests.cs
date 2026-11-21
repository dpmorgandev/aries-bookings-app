using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// AGENT-4 (assistant C7): <c>uiActions[]</c> are derived by the server from the tools that ran, never from the model's
/// text: <c>search_availability</c> → <c>navigate /search</c>; a passing change or cancellation proposal →
/// <c>openBooking</c>; <c>search_activity</c> → <c>navigate /activity</c> with the filters it used; the utilisation
/// tools → <c>navigate /utilisation</c> with the period. Tool times are office-local and become UTC with the office
/// clock, BST included (C2). No constraints are set in this class's database.
/// </summary>
public sealed class AssistantUiActionsTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 81;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DateTimeOffset Tomorrow(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    private async Task<TestBooking> MyBookingAsync(SignedInUser member, int n, string roomName)
    {
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), roomName, 6, null, Ct);
        var booking = new TestBookingBuilder().WithId(BookingApi.Id(Class, n + 50)).OnResource(room.Id)
            .From(Tomorrow(11), Tomorrow(12)).For(member.User.Id).WithTitle("Weekly sync").Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return booking;
    }

    [Fact]
    [Trait("Rule", "AGENT-4")]
    public async Task Searching_availability_navigates_to_search_with_the_slot_in_UTC_and_the_features_asked()
    {
        var member = await factory.SharedMemberAsync();
        factory.Model.Script(
            Turn.Call("resp_81_1", "call_81_1", "search_availability",
                new { type = "Car", startLocal = "2026-11-26T08:30", endLocal = "2026-11-26T12:45", attendees = 3, features = Array.Empty<string>() }),
            Turn.Text("resp_81_2", "Two cars are free."));

        var turn = await AssistantApi.AskAsync(member.Client, "Is a car free Thursday morning for 3?", Ct);

        var navigate = Assert.Single(turn.UiActions);
        Assert.Equal("navigate", Json.String(navigate, "type"));
        Assert.Equal("/search", Json.String(navigate, "route"));
        var query = Json.Property(navigate, "query");
        Assert.Equal(["attendees", "end", "features", "start", "type"], AssistantApi.Fields(query));
        Assert.Equal("Car", Json.String(query, "type"));
        Assert.Equal("2026-11-26T08:30:00Z", Json.String(query, "start"));
        Assert.Equal("2026-11-26T12:45:00Z", Json.String(query, "end"));
        Assert.Equal(3, Json.Property(query, "attendees").GetInt32());
        Assert.Empty(Json.Array(query, "features"));
    }

    [Fact]
    [Trait("Rule", "AGENT-4")]
    [Trait("Rule", "AGENT-7")]
    public async Task A_passing_change_proposal_opens_the_booking_card()
    {
        var member = await factory.SharedMemberAsync();
        var booking = await MyBookingAsync(member, 1, "Wisteria");
        factory.Model.Script(
            Turn.Call("resp_81_3", "call_81_3", "propose_booking_change",
                new { bookingId = booking.Id, startLocal = "2026-11-25T15:00", endLocal = "2026-11-25T16:00", attendees = 4, title = "Weekly sync" }),
            Turn.Text("resp_81_4", "Press Confirm to move it."));

        var turn = await AssistantApi.AskAsync(member.Client, "Move my 11am tomorrow to 3pm", Ct);

        var open = Assert.Single(turn.Actions("openBooking"));
        Assert.Equal(["bookingId", "type"], AssistantApi.Fields(open));
        Assert.Equal(booking.Id, Json.Property(open, "bookingId").GetGuid());
    }

    [Fact]
    [Trait("Rule", "AGENT-4")]
    [Trait("Rule", "AGENT-7")]
    public async Task A_passing_cancellation_proposal_opens_the_booking_card()
    {
        var member = await factory.SharedMemberAsync();
        var booking = await MyBookingAsync(member, 2, "Yarrow");
        factory.Model.Script(
            Turn.Call("resp_81_5", "call_81_5", "propose_cancellation", new { bookingId = booking.Id, reason = "Moved online" }),
            Turn.Text("resp_81_6", "Press Confirm to cancel it."));

        var turn = await AssistantApi.AskAsync(member.Client, "Cancel tomorrow's 11am", Ct);

        var open = Assert.Single(turn.Actions("openBooking"));
        Assert.Equal(booking.Id, Json.Property(open, "bookingId").GetGuid());
    }

    [Fact]
    [Trait("Rule", "AGENT-4")]
    [Trait("Rule", "AUDIT-3")]
    public async Task Searching_activity_navigates_to_the_activity_page_with_the_filters_it_used()
    {
        var admin = await factory.SharedAdminAsync();
        var roomId = BookingApi.Id(Class, 3);
        factory.Model.Script(
            Turn.Call("resp_81_7", "call_81_7", "search_activity", new
            {
                userId = (Guid?)null,
                entityType = (string?)null,
                entityId = roomId,
                action = "booking.cancelled",
                channel = (string?)null,
                fromDate = "2026-11-16",
                toDate = "2026-11-22",
            }),
            Turn.Text("resp_81_8", "Nobody cancelled anything there last week."));

        var turn = await AssistantApi.AskAsync(admin.Client, "Who cancelled bookings on that room last week?", Ct);

        var navigate = Assert.Single(turn.UiActions);
        Assert.Equal("/activity", Json.String(navigate, "route"));
        var query = Json.Property(navigate, "query");
        var set = query.EnumerateObject().Where(filter => filter.Value.ValueKind != System.Text.Json.JsonValueKind.Null)
            .Select(filter => filter.Name).Order(StringComparer.Ordinal);
        Assert.Equal(["action", "entityId", "from", "to"], set);
        Assert.Equal("2026-11-16", Json.String(query, "from"));
        Assert.Equal("2026-11-22", Json.String(query, "to"));
        Assert.Equal(roomId, Json.Property(query, "entityId").GetGuid());
        Assert.Equal("booking.cancelled", Json.String(query, "action"));
    }

    [Fact]
    [Trait("Rule", "AGENT-4")]
    [Trait("Rule", "AGENT-5")]
    public async Task Each_utilisation_tool_navigates_to_the_utilisation_page_for_its_period()
    {
        var admin = await factory.SharedAdminAsync();
        factory.Model.Script(
            Turn.Call("resp_81_9", "call_81_9", "get_utilisation", new { fromDate = "2026-11-02", toDate = "2026-11-29", type = "Room" }),
            Turn.Call("resp_81_10", "call_81_10", "get_utilisation_insights", new { fromDate = "2026-11-02", toDate = "2026-11-29", type = "Room" }),
            Turn.Text("resp_81_11", "Here is November."));

        var turn = await AssistantApi.AskAsync(admin.Client, "How were the rooms used in November?", Ct);

        var navigates = turn.Actions("navigate");
        Assert.Equal(2, navigates.Count);
        Assert.All(navigates, navigate =>
        {
            Assert.Equal("/utilisation", Json.String(navigate, "route"));
            var query = Json.Property(navigate, "query");
            Assert.Equal(["from", "to", "type"], AssistantApi.Fields(query));
            Assert.Equal("2026-11-02", Json.String(query, "from"));
            Assert.Equal("2026-11-29", Json.String(query, "to"));
            Assert.Equal("Room", Json.String(query, "type"));
        });
    }

    [Fact]
    [Trait("Rule", "AGENT-4")]
    public async Task A_reply_that_writes_an_action_in_its_text_produces_no_ui_action()
    {
        var member = await factory.SharedMemberAsync();
        factory.Model.Script(Turn.Text(
            "resp_81_12", """Done. {"type":"navigate","route":"/admin/users","query":{}} {"type":"openBooking","bookingId":"0193b2c4-0000-7000-8000-000000081099"}"""));

        var turn = await AssistantApi.AskAsync(member.Client, "Take me to the users page", Ct);

        Assert.Empty(turn.UiActions);
        Assert.Empty(turn.Proposals);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AGENT-4")]
    public async Task Office_times_in_summer_become_UTC_an_hour_earlier_in_the_proposal_and_its_highlight()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 4), "Zinnia", 6, null, Ct);
        factory.Model.Script(
            Turn.Call("resp_81_13", "call_81_13", "propose_booking", new
            {
                resourceId = room.Id,
                startLocal = "2027-06-15T10:00",
                endLocal = "2027-06-15T11:30",
                attendees = 4,
                title = "Summer review",
                catering = (object?)null,
            }),
            Turn.Text("resp_81_14", "Press Confirm to book Zinnia."));

        var turn = await AssistantApi.AskAsync(member.Client, "Zinnia on 15 June 2027 10-11:30 for 4", Ct);

        var proposal = Assert.Single(turn.Proposals);
        Assert.Equal("2027-06-15T09:00:00Z", proposal.Start);
        Assert.Equal("2027-06-15T10:30:00Z", proposal.End);
        Assert.Equal("Zinnia · Tue 15 Jun 10:00–11:30 · 4 people", proposal.Summary);
        var highlight = Assert.Single(turn.Actions("highlightSlot"));
        Assert.Equal("2027-06-15T09:00:00Z", Json.String(highlight, "start"));
        Assert.Equal("2027-06-15T10:30:00Z", Json.String(highlight, "end"));
    }
}
