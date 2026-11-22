using System.Net;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C12.2's booking scenarios (AGENT-1, AGENT-3, AGENT-4): search, then propose, gives a server-written
/// proposal, a <c>navigate</c> to <c>/search</c> and a <c>highlightSlot</c>; nothing is written by a messages turn;
/// <c>POST /api/assistant/proposals/{id}/confirmation</c> books it as the owner (200 <c>{proposal, booking,
/// uiActions: [openBooking]}</c>), and is 404 for anyone else, 409 AGENT-3 once the proposal is no longer open, and
/// the REST route's own 409 BOOK-1 when the slot was taken meanwhile (the proposal then <c>Failed</c>). Rejection is
/// 200 <c>Rejected</c>. Each outcome reaches the model as a developer note with the next turn (C5.6). Tomorrow is Wed
/// 25 Nov 2026, GMT, so office time equals UTC. No constraints are set in this class's database.
/// </summary>
public sealed class AssistantBookingScenarioTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 76;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private Task<TestResource> RoomAsync(int n, string name) =>
        BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), name, 8, ["Screen", "VideoConference"], Ct);

    private static object ProposeArguments(Guid resourceId, string title = "Vendor demo", int attendees = 6) => new
    {
        resource = resourceId,
        startLocal = "2026-11-25T14:00",
        endLocal = "2026-11-25T15:00",
        attendees,
        title,
        catering = (object?)null,
    };

    /// <summary>One turn of the signed-in user that proposes 14:00–15:00 tomorrow on the room; returns the proposal.</summary>
    private async Task<(WireTurn Turn, WireProposal Proposal)> ProposeAsync(SignedInUser user, TestResource room, string id)
    {
        factory.Model.Script(
            Turn.Call($"resp_{id}_1", $"call_{id}_1", "propose_booking", ProposeArguments(room.Id)),
            Turn.Text($"resp_{id}_2", $"I can book {room.Name} for you. Press Confirm."));
        var turn = await AssistantApi.AskAsync(user.Client, $"Book {room.Name} for 6 tomorrow 2-3pm", Ct);
        return (turn, Assert.Single(turn.Proposals));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AGENT-4")]
    [Trait("Rule", "AGENT-3")]
    public async Task Search_then_propose_gives_a_proposal_a_search_navigate_and_a_highlight_and_confirm_books_it()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(1, "Hazel");
        factory.Model.Script(
            Turn.Call("resp_76_1", "call_76_1", "search_availability",
                new { type = "Room", startLocal = "2026-11-25T14:00", endLocal = "2026-11-25T15:00", attendees = 6, features = new[] { "Screen" } }),
            Turn.Call("resp_76_2", "call_76_2", "propose_booking", ProposeArguments(room.Id)),
            Turn.Text("resp_76_3", "Hazel is free 14:00–15:00 tomorrow. Press Confirm to book it."));

        var turn = await AssistantApi.AskAsync(member.Client, "Book a room for 6 tomorrow 2–3pm with a screen", Ct);

        Assert.Equal("Hazel is free 14:00–15:00 tomorrow. Press Confirm to book it.", turn.Reply);
        var proposal = Assert.Single(turn.Proposals);
        Assert.Equal(AssistantApi.ProposalFields, proposal.Fields);
        Assert.Equal("CreateBooking", proposal.Kind);
        Assert.Equal("Hazel · 25/11/2026 14:00–15:00 · 6 people", proposal.Summary);
        Assert.Equal(room.Id, proposal.ResourceId);
        Assert.Equal("2026-11-25T14:00:00Z", proposal.Start);
        Assert.Equal("2026-11-25T15:00:00Z", proposal.End);
        Assert.Equal(6, proposal.Attendees);
        Assert.Null(proposal.BookingId);
        Assert.Equal("Pending", proposal.Status);
        Assert.Equal("2026-11-24T09:10:00Z", proposal.ExpiresAt);
        Assert.Equal(["navigate", "highlightSlot"], turn.UiActions.Select(action => Json.String(action, "type")));
        var navigate = turn.UiActions[0];
        Assert.Equal("/search", Json.String(navigate, "route"));
        var query = Json.Property(navigate, "query");
        Assert.Equal("Room", Json.String(query, "type"));
        Assert.Equal("2026-11-25T14:00:00Z", Json.String(query, "start"));
        Assert.Equal("2026-11-25T15:00:00Z", Json.String(query, "end"));
        Assert.Equal(6, Json.Property(query, "attendees").GetInt32());
        Assert.Equal(["Screen"], Json.Array(query, "features").Select(feature => feature.GetString()));
        var highlight = turn.UiActions[1];
        Assert.Equal(["end", "proposalId", "resourceId", "start", "type"], AssistantApi.Fields(highlight));
        Assert.Equal(room.Id, Json.Property(highlight, "resourceId").GetGuid());
        Assert.Equal("2026-11-25T14:00:00Z", Json.String(highlight, "start"));
        Assert.Equal("2026-11-25T15:00:00Z", Json.String(highlight, "end"));
        Assert.Equal(proposal.Id, Json.Property(highlight, "proposalId").GetGuid());

        var confirmed = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "confirm-76-1");

        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var body = await Json.ReadAsync(confirmed, Ct);
        Assert.Equal(["booking", "proposal", "uiActions"], AssistantApi.Fields(body));
        var after = WireProposal.From(Json.Property(body, "proposal"));
        Assert.Equal(proposal.Id, after.Id);
        Assert.Equal("Confirmed", after.Status);
        var bookingId = Json.Property(Json.Property(body, "booking"), "id").GetGuid();
        var expected = BookingReadBack.Active(bookingId, room, "2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z", 6, "Vendor demo", Person.Of(member));
        BookingReadBack.AssertBooking(Json.Property(body, "booking"), expected);
        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
        var open = Assert.Single(Json.Array(body, "uiActions"));
        Assert.Equal(["bookingId", "type"], AssistantApi.Fields(open));
        Assert.Equal("openBooking", Json.String(open, "type"));
        Assert.Equal(bookingId, Json.Property(open, "bookingId").GetGuid());
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task The_tool_output_of_a_passing_proposal_is_ok_with_its_id_and_the_server_written_summary_and_catering_shows_in_it()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(2, "Juniper");
        var itemId = BookingApi.Id(Class, 3);
        await CateringRows.InsertItemAsync(factory, itemId, "Club sandwiches", "Mixed club sandwiches", false, Ct);
        factory.Model.Script(
            Turn.Call("resp_76_4", "call_76_4", "propose_booking", new
            {
                resource = room.Id,
                startLocal = "2026-11-25T14:00",
                endLocal = "2026-11-25T15:00",
                attendees = 6,
                title = "Board lunch",
                catering = new { itemId, headcount = 6, notes = (string?)null },
            }),
            Turn.Text("resp_76_5", "Juniper with sandwiches is ready to confirm."));

        var turn = await AssistantApi.AskAsync(member.Client, "Juniper tomorrow 2-3pm for 6 with sandwiches", Ct);

        var proposal = Assert.Single(turn.Proposals);
        Assert.Equal("Juniper · 25/11/2026 14:00–15:00 · 6 people · catering: Club sandwiches ×6", proposal.Summary);
        var output = factory.Model.ToolOutputFor("call_76_4");
        Assert.True(Json.Property(output, "ok").GetBoolean());
        Assert.Equal(proposal.Id, Json.Property(output, "proposalId").GetGuid());
        Assert.Equal(proposal.Summary, Json.String(output, "summary"));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task A_messages_turn_that_proposes_writes_no_booking_and_no_activity_entry()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(4, "Kingsley");
        var before = await AssistantRows.WrittenCountsAsync(factory, Ct);

        var (_, proposal) = await ProposeAsync(member, room, "76_6");

        Assert.Equal("Pending", proposal.Status);
        Assert.Equal(before, await AssistantRows.WrittenCountsAsync(factory, Ct));
        Assert.Empty(await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    [Trait("Rule", "AGENT-2")]
    public async Task Confirming_another_users_proposal_is_404_and_books_nothing()
    {
        var owner = await factory.SharedMemberAsync();
        var other = await factory.SignInAs(Domain.Users.Role.Member);
        var room = await RoomAsync(5, "Laurel");
        var (_, proposal) = await ProposeAsync(owner, room, "76_8");

        var response = await AssistantApi.ConfirmAsync(other.Client, proposal.Id, Ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.Empty(await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Confirming_a_proposal_twice_is_409_AGENT_3_and_books_once()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(6, "Magnolia");
        var (_, proposal) = await ProposeAsync(member, room, "76_10");
        Assert.Equal(HttpStatusCode.OK, (await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct)).StatusCode);

        var again = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct);

        var problem = await Problem.AssertRuleAsync(again, HttpStatusCode.Conflict, "AGENT-3", Ct);
        Assert.StartsWith(AssistantApi.NoLongerOpen, Json.String(problem, "detail"), StringComparison.Ordinal);
        Assert.Single(await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "AGENT-2")]
    public async Task A_slot_taken_meanwhile_makes_the_confirmation_the_REST_409_BOOK_1_and_the_proposal_fails()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(7, "Nutmeg");
        var (_, proposal) = await ProposeAsync(member, room, "76_12");
        var someoneElse = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(factory, new TestBookingBuilder().WithId(BookingApi.Id(Class, 8)).OnResource(room.Id)
            .From(new DateTimeOffset(2026, 11, 25, 14, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 11, 25, 15, 0, 0, TimeSpan.Zero))
            .For(someoneElse.Id).Build(), Ct);

        var response = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct, "confirm-76-12");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Problem.AssertWords(problem, SignedWords.ResourceAlreadyBookedTitle, SignedWords.BookingClash("Nutmeg", "14:00–15:00 on 25/11/2026", 0));
        Assert.Equal(("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), BookingApi.Conflict(problem));
        Assert.NotEmpty(BookingApi.Alternatives(problem));
        Assert.Equal([BookingApi.Id(Class, 8)], await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
        var again = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct);
        await Problem.AssertRuleAsync(again, HttpStatusCode.Conflict, "AGENT-3", Ct);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Rejecting_a_proposal_is_200_Rejected_and_it_can_no_longer_be_confirmed()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(9, "Oakmoss");
        var (_, proposal) = await ProposeAsync(member, room, "76_14");

        var response = await AssistantApi.RejectAsync(member.Client, proposal.Id, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(["proposal"], AssistantApi.Fields(body));
        var rejected = WireProposal.From(Json.Property(body, "proposal"));
        Assert.Equal(proposal.Id, rejected.Id);
        Assert.Equal("Rejected", rejected.Status);
        var confirm = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct);
        await Problem.AssertRuleAsync(confirm, HttpStatusCode.Conflict, "AGENT-3", Ct);
        Assert.Empty(await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Rejecting_a_proposal_twice_is_409_AGENT_3()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(10, "Primrose");
        var (_, proposal) = await ProposeAsync(member, room, "76_16");
        Assert.Equal(HttpStatusCode.OK, (await AssistantApi.RejectAsync(member.Client, proposal.Id, Ct)).StatusCode);

        var again = await AssistantApi.RejectAsync(member.Client, proposal.Id, Ct);

        await Problem.AssertRuleAsync(again, HttpStatusCode.Conflict, "AGENT-3", Ct);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    [Trait("Rule", "AGENT-2")]
    public async Task Rejecting_another_users_proposal_is_404_and_it_stays_open_for_its_owner()
    {
        var owner = await factory.SharedMemberAsync();
        var other = await factory.SignInAs(Domain.Users.Role.Member);
        var room = await RoomAsync(11, "Quillwort");
        var (_, proposal) = await ProposeAsync(owner, room, "76_18");

        var response = await AssistantApi.RejectAsync(other.Client, proposal.Id, Ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.Equal(HttpStatusCode.OK, (await AssistantApi.ConfirmAsync(owner.Client, proposal.Id, Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task The_next_turn_tells_the_model_first_that_the_person_confirmed_the_proposal_and_which_booking_it_made()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(12, "Rosemary");
        var (first, proposal) = await ProposeAsync(member, room, "76_20");
        var confirmed = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct);
        var bookingId = Json.Property(Json.Property(await Json.ReadAsync(confirmed, Ct), "booking"), "id").GetGuid();
        factory.Model.Script(Turn.Text("resp_76_22", "Booked. Anything else?"));

        await AssistantApi.TurnAsync(member.Client, first.ConversationId, "Thanks, is it done?", Ct);

        var request = Assert.Single(factory.Model.Requests);
        Assert.Equal(2, request.Input.Count);
        var note = Assert.IsType<DeveloperNote>(request.Input[0]);
        Assert.Contains(proposal.Id.ToString(), note.Text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(bookingId.ToString(), note.Text, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Thanks, is it done?", Assert.IsType<UserText>(request.Input[1]).Text);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task The_next_turn_tells_the_model_first_that_the_person_declined_the_proposal()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(13, "Saffron");
        var (first, proposal) = await ProposeAsync(member, room, "76_23");
        Assert.Equal(HttpStatusCode.OK, (await AssistantApi.RejectAsync(member.Client, proposal.Id, Ct)).StatusCode);
        factory.Model.Script(Turn.Text("resp_76_25", "Understood, nothing booked."));

        await AssistantApi.TurnAsync(member.Client, first.ConversationId, "Never mind", Ct);

        var request = Assert.Single(factory.Model.Requests);
        var note = Assert.IsType<DeveloperNote>(request.Input[0]);
        Assert.Contains(proposal.Id.ToString(), note.Text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("declined", note.Text, StringComparison.OrdinalIgnoreCase);
        Assert.IsType<UserText>(request.Input[^1]);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    [Trait("Rule", "USER-2")]
    public async Task Confirming_without_a_token_is_401_USER_2()
    {
        var member = await factory.SharedMemberAsync();
        var room = await RoomAsync(14, "Tansy");
        var (_, proposal) = await ProposeAsync(member, room, "76_26");

        var response = await AssistantApi.ConfirmAsync(factory.CreateClient(), proposal.Id, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
        Assert.Empty(await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
    }
}
