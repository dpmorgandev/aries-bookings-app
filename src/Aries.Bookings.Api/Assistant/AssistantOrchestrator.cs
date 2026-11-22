using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C3: the turn loop. It records the message, sends the model the instructions, the queued notes and the text,
/// runs the tools the model asks for (each as the caller) and calls again with only their outputs, until a turn has no
/// tool calls. It never writes: the tools only preview (C5.7).
/// </summary>
public sealed class AssistantOrchestrator(
    IChatModel model, AssistantToolbox toolbox, AssistantStore store, IAssistantMessagesService messages, TimeProvider clock)
{
    /// <summary>Assistant C9: the reply when a message used its model calls and the model still wanted tools.</summary>
    public const string RoundsUsedReply = "I couldn't finish that — try a narrower request.";

    private const int MaxModelCalls = 6;
    private static readonly TimeSpan MessageTimeout = TimeSpan.FromSeconds(45);

    /// <summary>
    /// Runs one message of the conversation. An <see cref="AssistantUnavailableException"/> means the model could not
    /// answer (OpenAI failed, or the whole message took over 45 s).
    /// </summary>
    public async Task<Result<AssistantTurnResponse>> SendAsync(AssistantCaller caller, Conversation conversation, string text, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var recorded = await messages.RecordAsync(caller.ActorFor(), conversation.Id, text, ct);
        if (!recorded.IsSuccess)
        {
            conversation.ReleaseTurn();
            return Result<AssistantTurnResponse>.Failure([.. recorded.Violations]);
        }

        store.Touch(conversation);
        var notes = conversation.PendingNotes();
        var context = new ToolContext(caller.ActorFor(recorded.Value), conversation, new TurnEffects());
        IReadOnlyList<ModelInput> inputs = [.. notes.Select(note => new DeveloperNote(note)), new UserText(text)];

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(MessageTimeout);
        try
        {
            var finished = await RunRoundsAsync(AssistantInstructions.For(caller, now), ToolCatalog.For(caller.Role), conversation.LastResponseId, inputs, context, timeout.Token);
            conversation.LastResponseId = finished.ResponseId;
            conversation.Sent(notes.Count);
            var effects = context.Effects;
            return Result<AssistantTurnResponse>.Success(
                new AssistantTurnResponse(
                    conversation.Id, CitationMarkers.Only(finished.Reply, effects.Citations), effects.Proposals, effects.UiActions, effects.Citations));
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new AssistantUnavailableException();
        }
    }

    private sealed record Finished(string Reply, string? ResponseId);

    private async Task<Finished> RunRoundsAsync(
        string instructions,
        IReadOnlyList<ToolDefinition> tools,
        string? previousResponseId,
        IReadOnlyList<ModelInput> firstInputs,
        ToolContext context,
        CancellationToken ct)
    {
        var inputs = firstInputs;
        for (var calls = 1; ; calls++)
        {
            var turn = await model.NextAsync(new ModelRequest(instructions, previousResponseId, inputs, tools), ct);
            if (turn.ToolCalls.Count == 0)
            {
                return new Finished(turn.Text ?? string.Empty, turn.ResponseId);
            }

            if (calls == MaxModelCalls)
            {
                // Its tools are not run, so its response can't be continued: the next message starts afresh.
                return new Finished(RoundsUsedReply, null);
            }

            previousResponseId = turn.ResponseId;
            inputs = await RunToolsAsync(turn.ToolCalls, context, ct);
        }
    }

    private async Task<IReadOnlyList<ModelInput>> RunToolsAsync(IReadOnlyList<ToolCall> calls, ToolContext context, CancellationToken ct)
    {
        var outputs = new List<ModelInput>();
        foreach (var call in calls)
        {
            outputs.Add(new ToolOutput(call.CallId, await toolbox.RunAsync(call, context, ct)));
        }

        return outputs;
    }
}
