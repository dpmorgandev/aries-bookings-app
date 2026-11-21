using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Tests.Support;
using Microsoft.Extensions.Logging;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C12.4: <see cref="OpenAiAssistantModel"/> against <see cref="StubOpenAiTransport"/> answering with the
/// committed Responses JSON (<c>Recorded/</c>: a <c>function_call</c>, then text). It proves the adapter reads
/// <c>call_id</c>, name and arguments and the output text, sends tool results back as <c>function_call_output</c> with
/// <c>previous_response_id</c>, and sends C3.5's options on every call. No database, no network.
/// </summary>
public sealed class OpenAiAssistantModelTests
{
    private const string ModelName = "gpt-6-luna";
    private const string Instructions = "You help people book rooms and cars at one office. Now: Tue 24/11/2026 09:00 Europe/London.";
    private const string RecordedResponseId = "resp_0193b2c7f0a1c2d3e4f5a6b7c8d9e0f1";
    private const string RecordedCallId = "call_Qz7Rk2Lm9Vb4Xc1Tn8Hs5Wd3";

    private readonly string apiKey = TestSecrets.NewApiKey();
    private readonly StubOpenAiTransport transport = new();
    private readonly CapturingLoggerProvider logs = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Two of the approved tools (C12.3), as the toolbox would hand them over.</summary>
    private static IReadOnlyList<ToolDefinition> Tools()
    {
        var approved = JsonNode.Parse(RepositoryFiles.Read(RepositoryFiles.ApprovedTools))!.AsArray();
        return
        [
            .. approved
                .Where(tool => tool!["name"]!.GetValue<string>() is "search_availability" or "propose_booking")
                .Select(tool => new ToolDefinition(
                    tool!["name"]!.GetValue<string>(),
                    tool["description"]!.GetValue<string>(),
                    tool["parameters"]!.ToJsonString(),
                    tool["strict"]!.GetValue<bool>())),
        ];
    }

    private OpenAiAssistantModel Model() => new(
        new HttpClient(transport),
        apiKey,
        ModelName,
        new LoggerFactory([logs]).CreateLogger<OpenAiAssistantModel>(),
        new SecretRedactor([apiKey]));

    private static ModelRequest FirstCall() =>
        new(Instructions, null, [new UserText("Book a room for 6 tomorrow 2-3pm with a screen")], Tools());

    /// <summary>The text of a Responses input message, whether <c>content</c> is a string or a list of <c>input_text</c> parts.</summary>
    private static string MessageText(JsonElement item)
    {
        var content = Json.Property(item, "content");
        return content.ValueKind == JsonValueKind.String
            ? content.GetString()!
            : string.Concat(content.EnumerateArray().Select(part => Json.String(part, "text")));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_function_call_response_becomes_a_turn_with_its_response_id_call_id_name_and_arguments()
    {
        transport.RespondJson(HttpStatusCode.OK, RepositoryFiles.Read(RepositoryFiles.RecordedFunctionCall));

        var turn = await Model().NextAsync(FirstCall(), Ct);

        Assert.Equal(RecordedResponseId, turn.ResponseId);
        var call = Assert.Single(turn.ToolCalls);
        Assert.Equal(RecordedCallId, call.CallId);
        Assert.Equal("search_availability", call.Name);
        using var arguments = JsonDocument.Parse(call.ArgumentsJson);
        Assert.Equal("2026-11-25T14:00", Json.String(arguments.RootElement, "startLocal"));
        Assert.Equal(6, Json.Property(arguments.RootElement, "attendees").GetInt32());
        Assert.Null(turn.Text);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_text_response_becomes_a_turn_with_its_text_and_no_tool_calls()
    {
        transport.RespondJson(HttpStatusCode.OK, RepositoryFiles.Read(RepositoryFiles.RecordedText));

        var turn = await Model().NextAsync(FirstCall(), Ct);

        Assert.Equal("resp_0193b2c7f0a1c2d3e4f5a6b7c8d9e0f4", turn.ResponseId);
        Assert.Empty(turn.ToolCalls);
        Assert.Equal("Hazel is free tomorrow 14:00–15:00 and seats 8, with a screen. Shall I propose it?", turn.Text);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_tool_output_is_sent_back_as_function_call_output_with_the_previous_response_id()
    {
        transport.RespondJson(HttpStatusCode.OK, RepositoryFiles.Read(RepositoryFiles.RecordedText));
        const string output = """{"results":[{"id":"0193b2c4-0000-7000-8000-000000071001","name":"Hazel","seats":8}]}""";

        await Model().NextAsync(new ModelRequest(Instructions, RecordedResponseId, [new ToolOutput(RecordedCallId, output)], Tools()), Ct);

        var body = Assert.Single(transport.Sent).Body;
        Assert.Equal(RecordedResponseId, Json.String(body, "previous_response_id"));
        var item = Assert.Single(Json.Array(body, "input"));
        Assert.Equal("function_call_output", Json.String(item, "type"));
        Assert.Equal(RecordedCallId, Json.String(item, "call_id"));
        Assert.Equal(output, Json.String(item, "output"));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AGENT-3")]
    public async Task Developer_notes_and_the_user_text_are_sent_as_developer_and_user_messages_in_order()
    {
        transport.RespondJson(HttpStatusCode.OK, RepositoryFiles.Read(RepositoryFiles.RecordedText));
        const string note = "The person confirmed proposal 0193b2c4-0000-7000-8000-000000071002; booking 0193b2c4-0000-7000-8000-000000071003 made.";

        await Model().NextAsync(
            new ModelRequest(Instructions, RecordedResponseId, [new DeveloperNote(note), new UserText("And a car on Friday?")], Tools()), Ct);

        var input = Json.Array(Assert.Single(transport.Sent).Body, "input");
        Assert.Equal(2, input.Count);
        Assert.Equal("developer", Json.String(input[0], "role"));
        Assert.Equal(note, MessageText(input[0]));
        Assert.Equal("user", Json.String(input[1], "role"));
        Assert.Equal("And a car on Friday?", MessageText(input[1]));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    [Trait("Rule", "AGENT-6")]
    public async Task Every_call_posts_to_responses_with_the_model_instructions_tools_and_C3_5_options()
    {
        transport.RespondJson(HttpStatusCode.OK, RepositoryFiles.Read(RepositoryFiles.RecordedFunctionCall));

        await Model().NextAsync(FirstCall(), Ct);

        var sent = Assert.Single(transport.Sent);
        Assert.Equal(HttpMethod.Post, sent.Method);
        Assert.EndsWith("/responses", sent.Path, StringComparison.Ordinal);
        Assert.Equal($"Bearer {apiKey}", sent.Authorization);
        var body = sent.Body;
        Assert.Equal(ModelName, Json.String(body, "model"));
        Assert.Equal(Instructions, Json.String(body, "instructions"));
        Assert.False(Json.Property(body, "parallel_tool_calls").GetBoolean());
        Assert.Equal(800, Json.Property(body, "max_output_tokens").GetInt32());
        Assert.Equal("low", Json.String(Json.Property(body, "reasoning"), "effort"));
        Assert.Equal("auto", Json.String(body, "tool_choice"));
        Assert.True(Json.Property(body, "store").GetBoolean());
        Assert.True(!Json.Has(body, "previous_response_id") || Json.Property(body, "previous_response_id").ValueKind == JsonValueKind.Null);
        var tools = Json.Array(body, "tools");
        Assert.Equal(["search_availability", "propose_booking"], tools.Select(tool => Json.String(tool, "name")));
        Assert.All(tools, tool =>
        {
            Assert.Equal("function", Json.String(tool, "type"));
            Assert.True(Json.Property(tool, "strict").GetBoolean());
        });
        var expected = JsonNode.Parse(Tools()[0].ParametersJson);
        Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(Json.Property(tools[0], "parameters").GetRawText())),
            "The tool's parameters must be sent exactly as the toolbox defines them.");
        var user = Assert.Single(Json.Array(body, "input"));
        Assert.Equal("user", Json.String(user, "role"));
        Assert.Equal("Book a room for 6 tomorrow 2-3pm with a screen", MessageText(user));
    }
}
