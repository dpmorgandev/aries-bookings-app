using System.Globalization;

namespace Aries.Bookings.Api.Configuration;

/// <summary>
/// Architecture C10: <c>Clock:FixedNow</c> and the assistant's script keys exist for the UI check and are honoured only
/// in the E2e environment; anywhere else the app refuses to start if one is set.
/// </summary>
public static class TestOnlySettings
{
    public const string E2eEnvironment = "E2e";

    /// <summary>The UI check signs in from one address in every test, so the sign-in limit (api-contract C3.8) is lifted in E2e only.</summary>
    public const int E2eSignInPermitsPerMinute = 1000;

    private const string FixedNowKey = "Clock:FixedNow";
    private const string AssistantModelKey = "Assistant:Model";
    private const string ScriptedModel = "Scripted";
    private const string AssistantScriptPathKey = "Assistant:ScriptPath";

    /// <summary>The clock for this environment: the system clock, or in E2e the fixed instant when one is given.</summary>
    public static TimeProvider ClockFor(WebApplicationBuilder builder)
    {
        var configuration = builder.Configuration;
        var isE2e = builder.Environment.IsEnvironment(E2eEnvironment);
        if (!isE2e)
        {
            RefuseTestOnlyKeys(configuration);
        }

        return isE2e && configuration[FixedNowKey] is { Length: > 0 } fixedNow
            ? new FixedTimeProvider(ParseInstant(fixedNow))
            : TimeProvider.System;
    }

    private static void RefuseTestOnlyKeys(IConfiguration configuration)
    {
        string[] set =
        [
            .. new[] { FixedNowKey, AssistantScriptPathKey }.Where(key => !string.IsNullOrEmpty(configuration[key])),
            .. configuration[AssistantModelKey] == ScriptedModel ? new[] { $"{AssistantModelKey}={ScriptedModel}" } : [],
        ];
        if (set.Length > 0)
        {
            throw new InvalidOperationException(
                $"{string.Join(", ", set)} may be set only when ASPNETCORE_ENVIRONMENT is {E2eEnvironment}. Remove it from this environment's configuration.");
        }
    }

    private static DateTimeOffset ParseInstant(string text) =>
        DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var instant)
            ? instant.ToUniversalTime()
            : throw new InvalidOperationException($"{FixedNowKey} must be an instant such as 2026-11-23T10:00:00Z, not \"{text}\".");
}
