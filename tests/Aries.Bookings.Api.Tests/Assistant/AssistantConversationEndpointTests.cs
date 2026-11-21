using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// <c>POST /api/assistant/conversations</c> and <c>…/{id}/messages</c> (assistant C3.1, C6, C9): 201 <c>{id,
/// expiresAt}</c> 30 minutes on; a message is 1–1,000 characters (400 outside, keyed <c>$.text</c>); a conversation is
/// its owner's only (404 for anyone else, the model not called); every message is recorded as an
/// <c>assistant_messages</c> row (AUDIT-4, C11).
/// </summary>
public sealed class AssistantConversationEndpointTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 72;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Starting_a_conversation_is_201_with_its_id_and_an_expiry_30_minutes_on()
    {
        var member = await factory.SharedMemberAsync();

        var body = await AssistantApi.StartBodyAsync(member.Client, Ct);

        Assert.Equal(["expiresAt", "id"], AssistantApi.Fields(body));
        Assert.NotEqual(Guid.Empty, Json.Property(body, "id").GetGuid());
        Assert.Equal("2026-11-24T09:30:00Z", Json.String(body, "expiresAt"));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AUDIT-4")]
    public async Task A_message_of_exactly_1000_characters_is_answered_and_recorded_with_who_when_and_which_conversation()
    {
        var asker = await factory.SignInAs(Domain.Users.Role.Member);
        var conversationId = await AssistantApi.StartAsync(asker.Client, Ct);
        var text = "Which rooms are free on Thursday? " + new string('x', 1000 - 34);
        factory.Model.Script(Turn.Text("resp_72_1", "Larch and Rowan are free on Thursday."));

        var turn = await AssistantApi.TurnAsync(asker.Client, conversationId, text, Ct);

        Assert.Equal(AssistantApi.TurnFields, turn.Fields);
        Assert.Equal(conversationId, turn.ConversationId);
        Assert.Equal("Larch and Rowan are free on Thursday.", turn.Reply);
        Assert.Empty(turn.Proposals);
        var request = Assert.Single(factory.Model.Requests);
        Assert.Equal(text, Assert.IsType<Api.Assistant.UserText>(request.Input[^1]).Text);
        var row = Assert.Single(await AssistantRows.MessagesOfAsync(factory, asker.User.Id, Ct));
        Assert.Equal(conversationId, row.ConversationId);
        Assert.Equal(text, row.Text);
        Assert.Equal(TestClock.Now, row.CreatedAt);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_message_of_1001_characters_is_400_naming_text_and_the_model_is_not_called()
    {
        var member = await factory.SharedMemberAsync();
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();

        var response = await AssistantApi.SendAsync(member.Client, conversationId, new string('y', 1001), Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.text");
        Assert.Empty(factory.Model.Requests);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task An_empty_message_is_400_naming_text_and_the_model_is_not_called()
    {
        var member = await factory.SharedMemberAsync();
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();

        var response = await AssistantApi.SendAsync(member.Client, conversationId, string.Empty, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.text");
        Assert.Empty(factory.Model.Requests);
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    public async Task Another_users_conversation_is_404_and_the_model_is_not_called()
    {
        var owner = await factory.SharedMemberAsync();
        var other = await factory.SignInAs(Domain.Users.Role.Member);
        var conversationId = await AssistantApi.StartAsync(owner.Client, Ct);
        factory.Model.Script();

        var response = await AssistantApi.SendAsync(other.Client, conversationId, "What did they ask you?", Ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.Empty(factory.Model.Requests);
        Assert.Empty(await AssistantRows.MessagesOfAsync(factory, other.User.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task An_unknown_conversation_is_404()
    {
        var member = await factory.SharedMemberAsync();
        factory.Model.Script();

        var response = await AssistantApi.SendAsync(member.Client, BookingApi.Id(Class, 1), "Hello?", Ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
        Assert.Empty(factory.Model.Requests);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Starting_a_conversation_without_a_token_is_401_USER_2()
    {
        var response = await factory.CreateClient().PostAsync(AssistantApi.ConversationsPath, null, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }
}
