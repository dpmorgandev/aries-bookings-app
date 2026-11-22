namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C1.3: the assistant's whole configuration: the key (<c>OpenAI:ApiKey</c>, empty means none), the model
/// (<c>OpenAI:Model</c>) and the daily caps of C9 (<c>Assistant:DailyCapPerUser</c>, <c>Assistant:DailyCapGlobal</c>).
/// </summary>
public sealed record AssistantOptions(string? ApiKey, string Model, int DailyCapPerUser, int DailyCapGlobal)
{
    public const string DefaultModel = "gpt-6-luna";
    public const int DefaultDailyCapPerUser = 50;
    public const int DefaultDailyCapGlobal = 500;

    /// <summary>AGENT-6: with no key the assistant is off and says so.</summary>
    public bool IsEnabled => !string.IsNullOrWhiteSpace(ApiKey);

    /// <summary>AGENT-6: the compiler's own <c>ToString</c> prints every member, so it would print the key into any log line.</summary>
    public override string ToString() =>
        $"{nameof(AssistantOptions)} {{ {nameof(IsEnabled)} = {IsEnabled}, {nameof(Model)} = {Model}, {nameof(DailyCapPerUser)} = {DailyCapPerUser}, {nameof(DailyCapGlobal)} = {DailyCapGlobal} }}";

    public static AssistantOptions From(IConfiguration configuration) => new(
        configuration["OpenAI:ApiKey"],
        configuration["OpenAI:Model"] is { Length: > 0 } model ? model : DefaultModel,
        Cap(configuration, "Assistant:DailyCapPerUser", DefaultDailyCapPerUser),
        Cap(configuration, "Assistant:DailyCapGlobal", DefaultDailyCapGlobal));

    private static int Cap(IConfiguration configuration, string key, int fallback)
    {
        var cap = configuration.GetValue(key, fallback);
        return cap >= 1 ? cap : throw new InvalidOperationException($"{key} must be 1 or more, not {cap}.");
    }
}
