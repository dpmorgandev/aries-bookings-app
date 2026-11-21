// R5: the Responses API of the OpenAI SDK is marked experimental (OPENAI001); this adapter is the only file that uses it.
#pragma warning disable OPENAI001
using System.ClientModel;
using System.ClientModel.Primitives;
using Aries.Bookings.Api.Errors;
using OpenAI.Responses;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C1: the only file that uses the OpenAI SDK. <c>http</c> is the transport the SDK sends through (a stub in
/// the adapter test, C12.4); <c>apiKey</c> and <c>model</c> are <c>OpenAI:ApiKey</c> and <c>OpenAI:Model</c>. Every
/// failure reaches the caller as an <see cref="AssistantUnavailableException"/> (C8.3), logged at Warning with the
/// status code only: the SDK's own message echoes part of the key.
/// </summary>
public sealed class OpenAiAssistantModel : IChatModel
{
    private const int MaxOutputTokens = 800;
    private static readonly TimeSpan CallTimeout = TimeSpan.FromSeconds(20);

    private readonly ResponsesClient client;
    private readonly string model;
    private readonly ILogger<OpenAiAssistantModel> logger;
    private readonly SecretRedactor redactor;

    public OpenAiAssistantModel(HttpClient http, string apiKey, string model, ILogger<OpenAiAssistantModel> logger, SecretRedactor redactor)
    {
        // No retries: a second attempt would double the 20 s call limit, and the person can simply send the message again.
        var options = new ResponsesClientOptions
        {
            Transport = new HttpClientPipelineTransport(http),
            RetryPolicy = new ClientRetryPolicy(maxRetries: 0),
            NetworkTimeout = CallTimeout,
        };
        client = new ResponsesClient(new ApiKeyCredential(apiKey), options);
        this.model = model;
        this.logger = logger;
        this.redactor = redactor;
    }

    public async Task<ModelTurn> NextAsync(ModelRequest request, CancellationToken ct)
    {
        try
        {
            ClientResult<ResponseResult> result = await client.CreateResponseAsync(ToOptions(request), ct);
            return ToTurn(result.Value);
        }
        catch (ClientResultException failure)
        {
            LogStatus(failure.Status);
            throw new AssistantUnavailableException();
        }
        catch (HttpRequestException failure)
        {
            LogUnreachable(redactor.Redact(failure.Message));
            throw new AssistantUnavailableException();
        }
    }

    private CreateResponseOptions ToOptions(ModelRequest request)
    {
        var options = new CreateResponseOptions
        {
            Model = model,
            Instructions = request.Instructions,
            PreviousResponseId = request.PreviousResponseId,
            ParallelToolCallsEnabled = false,
            MaxOutputTokenCount = MaxOutputTokens,
            ReasoningOptions = new ResponseReasoningOptions { ReasoningEffortLevel = ResponseReasoningEffortLevel.Low },
            ToolChoice = ResponseToolChoice.CreateAutoChoice(),
            StoredOutputEnabled = true,
        };
        foreach (var input in request.Input)
        {
            options.InputItems.Add(ToItem(input));
        }

        foreach (var tool in request.Tools)
        {
            options.Tools.Add(ResponseTool.CreateFunctionTool(tool.Name, BinaryData.FromString(tool.ParametersJson), tool.Strict, tool.Description));
        }

        return options;
    }

    private static ResponseItem ToItem(ModelInput input) => input switch
    {
        UserText user => ResponseItem.CreateUserMessageItem(user.Text),
        DeveloperNote note => ResponseItem.CreateDeveloperMessageItem(note.Text),
        ToolOutput output => ResponseItem.CreateFunctionCallOutputItem(output.CallId, output.Json),
        _ => throw new ArgumentOutOfRangeException(nameof(input), input, "Every model input is a user text, a developer note or a tool output."),
    };

    private static ModelTurn ToTurn(ResponseResult response)
    {
        var calls = response.OutputItems
            .OfType<FunctionCallResponseItem>()
            .Select(call => new ToolCall(call.CallId, call.FunctionName, call.FunctionArguments.ToString()))
            .ToList();
        var text = response.GetOutputText();
        return new ModelTurn(response.Id, calls, string.IsNullOrEmpty(text) ? null : text);
    }

    private void LogStatus(int status) => logger.LogWarning("OpenAI answered with status {StatusCode}; the assistant is unavailable for this message", status);

    private void LogUnreachable(string reason) => logger.LogWarning("OpenAI could not be reached: {Reason}", reason);
}
