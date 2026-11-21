using System.Text.Json.Nodes;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Tests.Support;
using Microsoft.Extensions.Logging;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C12.5: the real adapter against OpenAI itself, run only when <c>OpenAI__ApiKey</c> is set in the
/// environment (David's machine; never CI, which has no key, so these skip there). Traited <c>Category=Live</c> and no
/// <c>Rule</c>: a skipped test proves no rule, and the rule tests above prove the same behaviour without the network.
/// Run them with <c>-- --filter-trait "Category=Live"</c>.
/// </summary>
public sealed class OpenAiLiveTests
{
    private const string KeyVariable = "OpenAI__ApiKey";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string KeyOrSkip()
    {
        var key = Environment.GetEnvironmentVariable(KeyVariable);
        Assert.SkipWhen(string.IsNullOrWhiteSpace(key), $"{KeyVariable} is not set, so the Live check does not run (assistant C12.5).");
        return key!;
    }

    private static ToolDefinition FindResources()
    {
        var tool = JsonNode.Parse(RepositoryFiles.Read(RepositoryFiles.ApprovedTools))!.AsArray()
            .Single(candidate => candidate!["name"]!.GetValue<string>() == "find_resources")!;
        return new ToolDefinition(
            "find_resources", tool["description"]!.GetValue<string>(), tool["parameters"]!.ToJsonString(), tool["strict"]!.GetValue<bool>());
    }

    private static OpenAiAssistantModel Model(string key, CapturingLoggerProvider logs) => new(
        new HttpClient(),
        key,
        "gpt-6-luna",
        new LoggerFactory([logs]).CreateLogger<OpenAiAssistantModel>(),
        new SecretRedactor([key]));

    [Fact]
    [Trait("Category", "Live")]
    public async Task Live_the_model_calls_find_resources_and_answers_its_output_in_text()
    {
        var key = KeyOrSkip();
        var logs = new CapturingLoggerProvider();
        var model = Model(key, logs);
        const string instructions = "You help people book rooms and cars at one office. Use tools for every fact.";

        var first = await model.NextAsync(
            new ModelRequest(instructions, null, [new UserText("Which rooms are there? Use find_resources with no filter.")], [FindResources()]), Ct);

        Assert.StartsWith("resp_", first.ResponseId, StringComparison.Ordinal);
        var call = Assert.Single(first.ToolCalls);
        Assert.Equal("find_resources", call.Name);

        var second = await model.NextAsync(
            new ModelRequest(instructions, first.ResponseId, [new ToolOutput(call.CallId, """[{"id":"r1","name":"Larch","type":"Room","seats":6,"location":"Floor 2"}]""")], [FindResources()]),
            Ct);

        Assert.Empty(second.ToolCalls);
        Assert.Contains("Larch", second.Text, StringComparison.Ordinal);
        Assert.DoesNotContain(logs.Lines, line => line.Contains(key, StringComparison.Ordinal));
    }
}
