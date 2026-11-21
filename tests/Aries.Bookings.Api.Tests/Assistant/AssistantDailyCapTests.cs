using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C9 and C12.2's daily cap, with <c>Assistant:DailyCapPerUser</c> set to 2: the third message of the office
/// day is 429 <c>/problems/assistant-daily-cap</c>, no <c>ruleId</c>, <c>Retry-After</c> = seconds to Europe/London
/// midnight, the plain words with the cap's own number; it is checked before the message is recorded or the model is
/// called, and the rest of the app still answers. The count is of <c>assistant_messages</c> rows since the start of
/// today in London, so yesterday's rows don't count and a row at today's 00:00 does. Now is Tue 24 Nov 2026 09:00
/// GMT, so London midnight is 15 h (54,000 s) away.
/// </summary>
public sealed class AssistantDailyCapTests(PerUserCapAssistantApiFactory factory) : IClassFixture<PerUserCapAssistantApiFactory>
{
    private const int Class = 74;

    private const string PerUserCapDetail = "You've used today's 2 assistant messages. It resets at midnight; the rest of the app works.";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task AssertDailyCapAsync(HttpResponseMessage response, string detail)
    {
        var problem = await Problem.AssertAsync(response, (HttpStatusCode)429, Ct);
        Assert.Equal(AssistantApi.DailyCapType, Json.String(problem, "type"));
        Assert.Equal(detail, Json.String(problem, "detail"));
        Assert.False(Json.Has(problem, "ruleId"), "The daily cap is spend protection, not a rule: no ruleId (assistant C9).");
        Assert.Equal(TimeSpan.FromSeconds(54_000), response.Headers.RetryAfter?.Delta);
    }

    private async Task InsertEarlierMessagesAsync(Guid userId, int first, DateTimeOffset at)
    {
        var conversationId = BookingApi.Id(Class, first + 50);
        await AssistantRows.InsertMessageAsync(factory, new AssistantMessageRow(BookingApi.Id(Class, first), userId, conversationId, "Earlier question", at), Ct);
        await AssistantRows.InsertMessageAsync(factory, new AssistantMessageRow(BookingApi.Id(Class, first + 1), userId, conversationId, "Earlier follow-up", at), Ct);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task With_the_cap_at_2_the_third_message_today_is_429_daily_cap_unrecorded_and_the_model_is_not_called()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();
        await AssistantApi.TurnAsync(member.Client, conversationId, "First question", Ct);
        await AssistantApi.TurnAsync(member.Client, conversationId, "Second question", Ct);

        var response = await AssistantApi.SendAsync(member.Client, conversationId, "Third question", Ct);

        await AssertDailyCapAsync(response, PerUserCapDetail);
        Assert.Equal(2, factory.Model.Requests.Count);
        Assert.Equal(["First question", "Second question"], (await AssistantRows.MessagesOfAsync(factory, member.User.Id, Ct)).Select(row => row.Text));
        Assert.Equal(HttpStatusCode.OK, (await member.Client.GetAsync("/api/me", Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task Two_messages_sent_at_23_59_59_yesterday_London_do_not_count_towards_today()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        await InsertEarlierMessagesAsync(member.User.Id, 1, new DateTimeOffset(2026, 11, 23, 23, 59, 59, TimeSpan.Zero));
        factory.Model.Script();

        var turn = await AssistantApi.AskAsync(member.Client, "Anything free today?", Ct);

        Assert.Equal(ScriptedChatModel.DefaultReply, turn.Reply);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task Two_messages_sent_at_00_00_today_London_count_so_the_next_is_429_daily_cap()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        await InsertEarlierMessagesAsync(member.User.Id, 11, new DateTimeOffset(2026, 11, 24, 0, 0, 0, TimeSpan.Zero));
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();

        var response = await AssistantApi.SendAsync(member.Client, conversationId, "One more?", Ct);

        await AssertDailyCapAsync(response, PerUserCapDetail);
        Assert.Empty(factory.Model.Requests);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task Another_users_messages_do_not_count_towards_the_per_user_cap()
    {
        var member = await factory.SignInAs(Domain.Users.Role.Member);
        var other = await BookingApi.InsertMemberAsync(factory, Ct);
        await InsertEarlierMessagesAsync(other.Id, 21, new DateTimeOffset(2026, 11, 24, 8, 0, 0, TimeSpan.Zero));
        factory.Model.Script();

        var turn = await AssistantApi.AskAsync(member.Client, "Can I still ask?", Ct);

        Assert.Equal(ScriptedChatModel.DefaultReply, turn.Reply);
        Assert.Single(factory.Model.Requests);
    }
}

/// <summary>
/// Assistant C9's cap for everyone, with <c>Assistant:DailyCapGlobal</c> set to 2: two messages today from other users
/// make a third user's message 429 <c>/problems/assistant-daily-cap</c> with the all-users words, unrecorded and with
/// the model not called.
/// </summary>
public sealed class AssistantGlobalDailyCapTests(GlobalCapAssistantApiFactory factory) : IClassFixture<GlobalCapAssistantApiFactory>
{
    private const int Class = 75;

    private const string GlobalCapDetail = "The assistant has reached today's limit for everyone. It resets at midnight; the rest of the app works.";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task Two_messages_today_from_others_make_a_third_users_message_429_with_the_limit_for_everyone()
    {
        var member = await factory.SharedMemberAsync();
        var first = await BookingApi.InsertMemberAsync(factory, Ct);
        var second = await BookingApi.InsertMemberAsync(factory, Ct);
        var at = new DateTimeOffset(2026, 11, 24, 8, 30, 0, TimeSpan.Zero);
        await AssistantRows.InsertMessageAsync(factory, new AssistantMessageRow(BookingApi.Id(Class, 1), first.Id, BookingApi.Id(Class, 11), "Morning question", at), Ct);
        await AssistantRows.InsertMessageAsync(factory, new AssistantMessageRow(BookingApi.Id(Class, 2), second.Id, BookingApi.Id(Class, 12), "Another question", at), Ct);
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script();

        var response = await AssistantApi.SendAsync(member.Client, conversationId, "Am I too late?", Ct);

        var problem = await Problem.AssertAsync(response, (HttpStatusCode)429, Ct);
        Assert.Equal(AssistantApi.DailyCapType, Json.String(problem, "type"));
        Assert.Equal(GlobalCapDetail, Json.String(problem, "detail"));
        Assert.False(Json.Has(problem, "ruleId"));
        Assert.Equal(TimeSpan.FromSeconds(54_000), response.Headers.RetryAfter?.Delta);
        Assert.Empty(factory.Model.Requests);
        Assert.Empty(await AssistantRows.MessagesOfAsync(factory, member.User.Id, Ct));
        Assert.Equal(HttpStatusCode.OK, (await member.Client.GetAsync("/api/resources", Ct)).StatusCode);
    }
}
