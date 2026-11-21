using System.Collections.Concurrent;
using System.Text.Json;
using Aries.Bookings.Api.Assistant;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C12.1: stands in for OpenAI. It answers each call with the next queued <see cref="ModelTurn"/> ("call
/// <c>propose_booking</c> with {…}", then "text") and records every <see cref="ModelRequest"/> it was sent. With nothing
/// queued it answers <see cref="DefaultReply"/>, so a test that only needs a turn to happen queues nothing. One per
/// factory (a singleton in the app); tests in a class run one after another, and each starts with <see cref="Script"/>.
/// </summary>
public sealed class ScriptedChatModel : IChatModel
{
    public const string DefaultReply = "Scripted reply with nothing to do.";

    private readonly ConcurrentQueue<ModelTurn> turns = new();
    private readonly ConcurrentQueue<ModelRequest> requests = new();
    private int defaults;

    /// <summary>Every request since the last <see cref="Script"/>, in the order the app sent them.</summary>
    public IReadOnlyList<ModelRequest> Requests => [.. requests];

    /// <summary>Forgets what was queued and recorded, then queues <paramref name="script"/>.</summary>
    public void Script(params ModelTurn[] script)
    {
        turns.Clear();
        requests.Clear();
        foreach (var turn in script)
        {
            turns.Enqueue(turn);
        }
    }

    public Task<ModelTurn> NextAsync(ModelRequest request, CancellationToken ct)
    {
        requests.Enqueue(request);
        return Task.FromResult(turns.TryDequeue(out var turn)
            ? turn
            : new ModelTurn($"resp_default_{Interlocked.Increment(ref defaults)}", [], DefaultReply));
    }

    /// <summary>The <see cref="ToolOutput"/> the app sent back for <paramref name="callId"/>, parsed.</summary>
    public JsonElement ToolOutputFor(string callId)
    {
        var outputs = Requests.SelectMany(request => request.Input).OfType<ToolOutput>().Where(output => output.CallId == callId).ToList();
        var output = Assert.Single(outputs);
        using var document = JsonDocument.Parse(output.Json);
        return document.RootElement.Clone();
    }
}

/// <summary>Scripted model turns. Tool arguments are written as the model writes them: JSON with every property present.</summary>
public static class Turn
{
    private static readonly JsonSerializerOptions ArgumentJson = new(JsonSerializerDefaults.Web);

    /// <summary>One tool call; <paramref name="arguments"/> is serialised as-is (its property names are the schema's).</summary>
    public static ModelTurn Call(string responseId, string callId, string tool, object arguments) =>
        new(responseId, [new ToolCall(callId, tool, JsonSerializer.Serialize(arguments, ArgumentJson))], null);

    /// <summary>One tool call whose arguments are exactly <paramref name="argumentsJson"/> (e.g. JSON that fails to bind).</summary>
    public static ModelTurn RawCall(string responseId, string callId, string tool, string argumentsJson) =>
        new(responseId, [new ToolCall(callId, tool, argumentsJson)], null);

    public static ModelTurn Text(string responseId, string text) => new(responseId, [], text);
}
