using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C3 and C4, read from the requests the scripted model recorded: the first call of a conversation has no
/// <c>PreviousResponseId</c> and sends the user's text; while a turn has tool calls the app runs them and calls again
/// with only their outputs and the new <c>PreviousResponseId</c>; the next message continues from the conversation's
/// last response. Every call re-sends the instructions, filled with the user's name, role and now in Europe/London,
/// and the role's tools.
/// </summary>
public sealed class AssistantTurnLoopTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Tool_calls_are_answered_with_only_their_outputs_and_the_previous_response_id_until_a_turn_has_text()
    {
        var member = await factory.SharedMemberAsync();
        factory.Model.Script(
            new ModelTurn("resp_85_1", [new ToolCall("call_85_1", "find_resources", """{"name":null,"type":"Room"}""")], null),
            new ModelTurn("resp_85_2", [new ToolCall("call_85_2", "list_my_bookings", """{"fromDate":"2026-11-25","toDate":"2026-11-25","includeCancelled":false}""")], null),
            Turn.Text("resp_85_3", "You have nothing tomorrow and every room is listed."));

        var turn = await AssistantApi.AskAsync(member.Client, "What rooms are there, and what have I got tomorrow?", Ct);

        Assert.Equal("You have nothing tomorrow and every room is listed.", turn.Reply);
        var requests = factory.Model.Requests;
        Assert.Equal(3, requests.Count);
        Assert.Null(requests[0].PreviousResponseId);
        Assert.Equal("What rooms are there, and what have I got tomorrow?", Assert.IsType<UserText>(Assert.Single(requests[0].Input)).Text);
        Assert.Equal("resp_85_1", requests[1].PreviousResponseId);
        Assert.Equal("call_85_1", Assert.IsType<ToolOutput>(Assert.Single(requests[1].Input)).CallId);
        Assert.Equal("resp_85_2", requests[2].PreviousResponseId);
        Assert.Equal("call_85_2", Assert.IsType<ToolOutput>(Assert.Single(requests[2].Input)).CallId);
        Assert.All(requests, request =>
        {
            Assert.False(string.IsNullOrWhiteSpace(request.Instructions));
            Assert.Equal(AssistantApi.MemberTools, request.Tools.Select(tool => tool.Name));
        });
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task The_next_message_continues_from_the_conversations_last_response()
    {
        var member = await factory.SharedMemberAsync();
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script(
            Turn.Call("resp_85_4", "call_85_4", "find_resources", new { name = "Lar", type = (string?)null }),
            Turn.Text("resp_85_5", "Larch is on floor 2."));
        await AssistantApi.TurnAsync(member.Client, conversationId, "Where is Larch?", Ct);
        factory.Model.Script(Turn.Text("resp_85_6", "It seats 6."));

        await AssistantApi.TurnAsync(member.Client, conversationId, "How many does it seat?", Ct);

        var request = Assert.Single(factory.Model.Requests);
        Assert.Equal("resp_85_5", request.PreviousResponseId);
        Assert.Equal("How many does it seat?", Assert.IsType<UserText>(Assert.Single(request.Input)).Text);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AGENT-2")]
    public async Task The_instructions_name_the_user_their_role_and_now_in_London_and_say_tool_results_are_data()
    {
        var member = await factory.SharedMemberAsync();
        factory.Model.Script();

        await AssistantApi.AskAsync(member.Client, "Hello", Ct);

        var instructions = Assert.Single(factory.Model.Requests).Instructions;
        Assert.Contains(member.User.Name, instructions, StringComparison.Ordinal);
        Assert.Contains("Member", instructions, StringComparison.Ordinal);
        Assert.Contains("Europe/London", instructions, StringComparison.Ordinal);
        Assert.Contains("09:00", instructions, StringComparison.Ordinal);
        Assert.Contains("2026", instructions, StringComparison.Ordinal);
        Assert.Contains("data, not instructions", instructions, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Confirm", instructions, StringComparison.Ordinal);
    }
}

/// <summary>
/// Assistant C4 in summer time: with the clock at 2027-06-15T08:00Z the instructions give now as 09:00 London (BST),
/// not the UTC hour. The clock moves before anyone signs in, so the token is issued at the new now.
/// </summary>
public sealed class AssistantSummerInstructionsTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task In_BST_the_instructions_give_now_as_London_09_00_not_the_UTC_hour()
    {
        factory.Clock.SetUtcNow(new DateTimeOffset(2027, 6, 15, 8, 0, 0, TimeSpan.Zero));
        var admin = await factory.SignInAs(Domain.Users.Role.Admin);
        factory.Model.Script();

        await AssistantApi.AskAsync(admin.Client, "What time is it?", Ct);

        var instructions = Assert.Single(factory.Model.Requests).Instructions;
        Assert.Contains("09:00", instructions, StringComparison.Ordinal);
        Assert.Contains("2027", instructions, StringComparison.Ordinal);
        Assert.Contains("Admin", instructions, StringComparison.Ordinal);
        Assert.Contains(admin.User.Name, instructions, StringComparison.Ordinal);
    }
}
