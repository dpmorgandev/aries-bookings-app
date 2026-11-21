using Aries.Bookings.Api.Errors;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C1: the only file that uses the OpenAI SDK. <c>http</c> is the transport the SDK sends through (a stub in
/// the adapter test, C12.4); <c>apiKey</c> and <c>model</c> are <c>OpenAI:ApiKey</c> and <c>OpenAI:Model</c>.
/// </summary>
public sealed class OpenAiAssistantModel : IChatModel
{
    public OpenAiAssistantModel(HttpClient http, string apiKey, string model, ILogger<OpenAiAssistantModel> logger, SecretRedactor redactor)
    {
        throw new NotImplementedException();
    }

    public Task<ModelTurn> NextAsync(ModelRequest request, CancellationToken ct) => throw new NotImplementedException();
}
