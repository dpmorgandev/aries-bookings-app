namespace Aries.Bookings.Api.Assistant;

/// <summary>Assistant C8.2: registered when there is no OpenAI key. The controller answers 503 before it is reached; this is the backstop.</summary>
public sealed class UnavailableAssistantModel : IChatModel
{
    public Task<ModelTurn> NextAsync(ModelRequest request, CancellationToken ct) => throw new AssistantUnavailableException();
}
