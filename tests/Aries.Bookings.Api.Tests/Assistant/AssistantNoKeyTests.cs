using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// AGENT-6 with no OpenAI key (assistant C8.2, testing C6): the status says the assistant is off and why; starting a
/// conversation and sending a message are 503 <c>/problems/assistant-unavailable</c> with <c>ruleId: AGENT-6</c>; every
/// other route still works. The DAG's "with no key set, the panel says so and every other test passes" is also the
/// whole suite: the plain <see cref="ApiFactory"/> sets no key.
/// </summary>
public sealed class AssistantNoKeyTests(NoKeyAssistantApiFactory factory) : IClassFixture<NoKeyAssistantApiFactory>
{
    private const int Class = 71;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task Without_a_key_the_status_is_disabled_with_reason_NoKey_and_booking_by_REST_still_works()
    {
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 1), "Quince", 6, null, Ct);

        var status = await member.Client.GetAsync(AssistantApi.StatusPath, Ct);

        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
        var body = await Json.ReadAsync(status, Ct);
        Assert.Equal(["enabled", "model", "reason"], AssistantApi.Fields(body));
        Assert.False(Json.Property(body, "enabled").GetBoolean());
        Assert.Equal("NoKey", Json.String(body, "reason"));
        Assert.Equal("gpt-6-luna", Json.String(body, "model"));
        var booking = await BookingApi.CreateAsync(
            member.Client, BookingApi.CreateBody(room.Id, "2026-11-25T13:00:00Z", "2026-11-25T14:00:00Z", 3, "Offline planning"), Ct);
        Assert.Equal("Offline planning", Json.String(booking, "title"));
        Assert.Equal(HttpStatusCode.OK, (await member.Client.GetAsync("/api/me", Ct)).StatusCode);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task Without_a_key_starting_a_conversation_is_503_assistant_unavailable_AGENT_6()
    {
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.PostAsync(AssistantApi.ConversationsPath, null, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.ServiceUnavailable, "AGENT-6", Ct, AssistantApi.UnavailableType);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task Without_a_key_sending_a_message_is_503_assistant_unavailable_AGENT_6_and_nothing_is_recorded()
    {
        var member = await factory.SharedMemberAsync();

        var response = await AssistantApi.SendAsync(member.Client, BookingApi.Id(Class, 2), "Book a room for 4 tomorrow at 10", Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.ServiceUnavailable, "AGENT-6", Ct, AssistantApi.UnavailableType);
        Assert.Empty(await AssistantRows.MessagesOfAsync(factory, member.User.Id, Ct));
    }
}
