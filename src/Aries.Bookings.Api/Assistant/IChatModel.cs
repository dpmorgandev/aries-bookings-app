namespace Aries.Bookings.Api.Assistant;

/// <summary>Assistant C1: one model call of the turn loop (C3). The real model is OpenAI's; tests script it (C12.1).</summary>
public interface IChatModel
{
    Task<ModelTurn> NextAsync(ModelRequest request, CancellationToken ct);
}

/// <summary>Assistant C1: what one model call sends.</summary>
public sealed record ModelRequest(
    string Instructions,
    string? PreviousResponseId,
    IReadOnlyList<ModelInput> Input,
    IReadOnlyList<ToolDefinition> Tools);

/// <summary>Assistant C1: <c>ModelInput</c> = <see cref="UserText"/> | <see cref="DeveloperNote"/> | <see cref="ToolOutput"/>.</summary>
public abstract record ModelInput;

public sealed record UserText(string Text) : ModelInput;

public sealed record DeveloperNote(string Text) : ModelInput;

public sealed record ToolOutput(string CallId, string Json) : ModelInput;

/// <summary>Assistant C1: what one model call returns.</summary>
public sealed record ModelTurn(string ResponseId, IReadOnlyList<ToolCall> ToolCalls, string? Text);

public sealed record ToolCall(string CallId, string Name, string ArgumentsJson);

/// <summary>One function tool (assistant C2): its JSON schema in <c>ParametersJson</c>, sent with <c>strict</c>.</summary>
public sealed record ToolDefinition(string Name, string Description, string ParametersJson, bool Strict);
