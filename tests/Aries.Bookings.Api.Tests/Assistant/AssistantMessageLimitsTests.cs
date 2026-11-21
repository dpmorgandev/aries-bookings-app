using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C9's per-conversation and per-user limits: 20 user turns in one conversation, then 409
/// <c>/problems/assistant-turn-limit</c>; 20 messages per user in 10 minutes (the built-in rate limiter, partitioned by
/// <c>sub</c>), then 429 <c>/problems/rate-limited</c> with <c>Retry-After</c>, and another user is not held back; 6
/// model calls per message, then the fixed reply. Each test signs in its own user, so one test's messages never count
/// against another's limit.
/// </summary>
public sealed class AssistantMessageLimitsTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task The_21st_turn_in_one_conversation_is_409_assistant_turn_limit_and_the_model_is_not_called()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();
        for (var turn = 1; turn <= 20; turn++)
        {
            await AssistantApi.TurnAsync(member.Client, conversationId, $"Question {turn}", Ct);
        }

        var response = await AssistantApi.SendAsync(member.Client, conversationId, "Question 21", Ct);

        var problem = await Problem.AssertAsync(response, HttpStatusCode.Conflict, Ct);
        Assert.Equal(AssistantApi.TurnLimitType, Json.String(problem, "type"));
        Assert.Equal(20, factory.Model.Requests.Count);
        Assert.Equal(20, (await AssistantRows.MessagesOfAsync(factory, member.User.Id, Ct)).Count);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task The_21st_message_in_10_minutes_is_429_rate_limited_with_Retry_After_and_another_user_still_gets_answers()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        var other = await factory.SignInAs(Domain.Users.Role.Member);
        var first = await AssistantApi.StartAsync(member.Client, Ct);
        var second = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();
        for (var message = 1; message <= 20; message++)
        {
            await AssistantApi.TurnAsync(member.Client, message <= 10 ? first : second, $"Message {message}", Ct);
        }

        var response = await AssistantApi.SendAsync(member.Client, second, "Message 21", Ct);

        var problem = await Problem.AssertAsync(response, (HttpStatusCode)429, Ct);
        Assert.Equal(AssistantApi.RateLimitedType, Json.String(problem, "type"));
        Assert.True(response.Headers.RetryAfter is not null, "A 429 carries Retry-After (assistant C9).");
        Assert.Equal(20, factory.Model.Requests.Count);
        var turn = await AssistantApi.AskAsync(other.Client, "Is anything free at noon?", Ct);
        Assert.Equal(ScriptedChatModel.DefaultReply, turn.Reply);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_message_stops_after_6_model_calls_with_the_narrower_request_reply()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        var noFilter = new { name = (string?)null, type = (string?)null };
        factory.Model.Script(
            Turn.Call("resp_73_1", "call_73_1", "find_resources", noFilter),
            Turn.Call("resp_73_2", "call_73_2", "find_resources", noFilter),
            Turn.Call("resp_73_3", "call_73_3", "find_resources", noFilter),
            Turn.Call("resp_73_4", "call_73_4", "find_resources", noFilter),
            Turn.Call("resp_73_5", "call_73_5", "find_resources", noFilter),
            Turn.Call("resp_73_6", "call_73_6", "find_resources", noFilter),
            Turn.Call("resp_73_7", "call_73_7", "find_resources", noFilter));

        var turn = await AssistantApi.AskAsync(member.Client, "Keep looking until you find something", Ct);

        Assert.Equal(AssistantApi.RoundsUsedReply, turn.Reply);
        Assert.Equal(6, factory.Model.Requests.Count);
    }
}
