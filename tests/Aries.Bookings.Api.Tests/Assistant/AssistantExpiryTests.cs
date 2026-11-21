using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C9's times, read from the app's <c>TimeProvider</c> (the factory's <c>FakeTimeProvider</c>): a
/// conversation expires after 30 idle minutes, sliding with each message (404 after); a proposal expires 10 minutes
/// after it was made (409 AGENT-3 after). Every test moves the clock on, so each reads "now" from the clock it was
/// handed rather than a literal, and books a slot days ahead that the moves can't reach.
/// </summary>
public sealed class AssistantExpiryTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 77;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<(Guid ConversationId, WireProposal Proposal, TestResource Room)> ProposeAsync(SignedInUser member, int n, string name)
    {
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, n), name, 6, null, Ct);
        factory.Model.Script(
            Turn.Call($"resp_77_{n}_1", $"call_77_{n}_1", "propose_booking", new
            {
                resourceId = room.Id,
                startLocal = "2026-11-27T10:00",
                endLocal = "2026-11-27T11:00",
                attendees = 4,
                title = "Friday sync",
                catering = (object?)null,
            }),
            Turn.Text($"resp_77_{n}_2", "Press Confirm to book it."));
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        var turn = await AssistantApi.TurnAsync(member.Client, conversationId, $"{name} on Friday at 10 for 4", Ct);
        return (conversationId, Assert.Single(turn.Proposals), room);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_conversation_idle_for_31_minutes_is_404_and_the_model_is_not_called()
    {
        var member = await factory.SharedMemberAsync();
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Clock.Advance(TimeSpan.FromMinutes(31));
        factory.Model.Script();

        var response = await AssistantApi.SendAsync(member.Client, conversationId, "Still there?", Ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.Empty(factory.Model.Requests);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Each_message_slides_the_expiry_so_two_messages_29_minutes_apart_are_both_answered()
    {
        var member = await factory.SharedMemberAsync();
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();
        factory.Clock.Advance(TimeSpan.FromMinutes(29));
        await AssistantApi.TurnAsync(member.Client, conversationId, "First, after 29 minutes", Ct);
        factory.Clock.Advance(TimeSpan.FromMinutes(29));

        var turn = await AssistantApi.TurnAsync(member.Client, conversationId, "Again, 58 minutes after the start", Ct);

        Assert.Equal(ScriptedChatModel.DefaultReply, turn.Reply);
        Assert.Equal(2, factory.Model.Requests.Count);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task A_proposal_expires_10_minutes_after_it_was_made()
    {
        var member = await factory.SharedMemberAsync();
        var madeAt = factory.Clock.GetUtcNow();

        var (_, proposal, _) = await ProposeAsync(member, 1, "Alder");

        Assert.Equal(AssistantApi.Wire(madeAt.AddMinutes(10)), proposal.ExpiresAt);
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Confirming_a_proposal_11_minutes_after_it_was_made_is_409_AGENT_3_and_books_nothing()
    {
        var member = await factory.SharedMemberAsync();
        var (_, proposal, room) = await ProposeAsync(member, 2, "Blackthorn");
        factory.Clock.Advance(TimeSpan.FromMinutes(11));

        var response = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "AGENT-3", Ct);
        Assert.StartsWith(AssistantApi.NoLongerOpen, Json.String(problem, "detail"), StringComparison.Ordinal);
        Assert.Empty(await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-3")]
    public async Task Confirming_a_proposal_9_minutes_after_it_was_made_books_it()
    {
        var member = await factory.SharedMemberAsync();
        var (_, proposal, room) = await ProposeAsync(member, 3, "Cedar");
        factory.Clock.Advance(TimeSpan.FromMinutes(9));

        var response = await AssistantApi.ConfirmAsync(member.Client, proposal.Id, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(await AssistantRows.ActiveBookingIdsAsync(factory, room.Id, Ct));
    }
}
