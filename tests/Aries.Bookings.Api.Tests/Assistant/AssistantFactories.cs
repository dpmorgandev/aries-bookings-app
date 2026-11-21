using System.Globalization;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Tests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Testing C5 and assistant C12.1: the app with an OpenAI key configured (a fake one made at run time, never a real
/// key) and <see cref="ScriptedChatModel"/> registered in place of the real model, so the assistant is on and no call
/// leaves the process. <c>OpenAI:Model</c> is left unset, so the app's own default (<c>gpt-6-luna</c>, C1.3) shows.
/// Every log line is captured (<see cref="Logs"/>). The plain <see cref="ApiFactory"/> sets no key: every other test
/// class runs with the assistant off (AGENT-6).
/// </summary>
public class AssistantApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    public ScriptedChatModel Model { get; } = new();

    /// <summary>The configured <c>OpenAI:ApiKey</c>: fake, made at run time.</summary>
    public string ApiKey { get; } = TestSecrets.NewApiKey();

    public CapturingLoggerProvider Logs { get; } = new();

    /// <summary><c>Assistant:DailyCapPerUser</c>; null leaves the app's default (50).</summary>
    protected virtual int? DailyCapPerUser => null;

    /// <summary><c>Assistant:DailyCapGlobal</c>; null leaves the app's default (500).</summary>
    protected virtual int? DailyCapGlobal => null;

    protected virtual string? ConfiguredApiKey => ApiKey;

    /// <summary>False keeps the app's own model registration (no key: <c>UnavailableAssistantModel</c>).</summary>
    protected virtual bool ReplacesModel => true;

    /// <summary>The <see cref="IChatModel"/> the app gets when <see cref="ReplacesModel"/>.</summary>
    protected virtual IChatModel CreateModel(IServiceProvider services) => Model;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("OpenAI:ApiKey", ConfiguredApiKey ?? string.Empty);
        if (DailyCapPerUser is { } perUser)
        {
            builder.UseSetting("Assistant:DailyCapPerUser", perUser.ToString(CultureInfo.InvariantCulture));
        }

        if (DailyCapGlobal is { } global)
        {
            builder.UseSetting("Assistant:DailyCapGlobal", global.ToString(CultureInfo.InvariantCulture));
        }
    }

    protected override void ConfigureExtraTestServices(IServiceCollection services)
    {
        services.AddSingleton<ILoggerProvider>(Logs);
        if (ReplacesModel)
        {
            services.RemoveAll<IChatModel>();
            services.AddSingleton<IChatModel>(CreateModel);
        }
    }
}

/// <summary>
/// AGENT-6 (assistant C8.2): no key. <c>OpenAI:ApiKey</c> is set to empty, so a key in the machine's environment
/// (<c>OpenAI__ApiKey</c>, used by the Live tests) can't turn the assistant on here; the app keeps its own model
/// registration (<c>UnavailableAssistantModel</c>).
/// </summary>
public sealed class NoKeyAssistantApiFactory(PostgresFixture postgres) : AssistantApiFactory(postgres)
{
    protected override string? ConfiguredApiKey => null;

    protected override bool ReplacesModel => false;
}

/// <summary>Assistant C9 and C12.2: the per-user daily cap set to 2.</summary>
public sealed class PerUserCapAssistantApiFactory(PostgresFixture postgres) : AssistantApiFactory(postgres)
{
    protected override int? DailyCapPerUser => 2;
}

/// <summary>Assistant C9: the cap for all users together set to 2.</summary>
public sealed class GlobalCapAssistantApiFactory(PostgresFixture postgres) : AssistantApiFactory(postgres)
{
    protected override int? DailyCapGlobal => 2;
}

/// <summary>
/// Assistant C8.1, C8.3 and architecture C10: the real <see cref="OpenAiAssistantModel"/> over
/// <see cref="StubOpenAiTransport"/>, with the app's own logger and <see cref="SecretRedactor"/>, so a forced OpenAI 401,
/// 500 or network failure runs the same path a live one would, and every log line it writes is captured.
/// </summary>
public sealed class OpenAiTransportApiFactory(PostgresFixture postgres) : AssistantApiFactory(postgres)
{
    public const string ModelName = "gpt-6-luna";

    public StubOpenAiTransport Transport { get; } = new();

    protected override IChatModel CreateModel(IServiceProvider services) =>
        new OpenAiAssistantModel(
            new HttpClient(Transport),
            ApiKey,
            ModelName,
            services.GetRequiredService<ILogger<OpenAiAssistantModel>>(),
            services.GetRequiredService<SecretRedactor>());
}
