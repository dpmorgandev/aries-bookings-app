using Aries.Bookings.Api.Errors;

namespace Aries.Bookings.Api.Assistant;

public static class AssistantServiceCollectionExtensions
{
    /// <summary>
    /// The assistant (assistant C1, C8): options read from configuration when first needed, the model (OpenAI's with a
    /// key, <see cref="UnavailableAssistantModel"/> without), the in-memory store, the limits, the toolbox and the turn loop.
    /// </summary>
    public static IServiceCollection AddAssistant(this IServiceCollection services)
    {
        services.AddSingleton(provider => AssistantOptions.From(provider.GetRequiredService<IConfiguration>()));
        services.AddSingleton<IChatModel>(ModelFor);
        services.AddMemoryCache();
        services.AddSingleton<AssistantStore>();
        services.AddSingleton<AssistantRateLimiter>();
        services.AddScoped<AssistantLimits>();
        services.AddScoped<OversightTools>();
        services.AddScoped<AssistantToolbox>();
        services.AddScoped<AssistantOrchestrator>();
        services.AddScoped<AssistantProposals>();
        return services;
    }

    private static IChatModel ModelFor(IServiceProvider provider)
    {
        var options = provider.GetRequiredService<AssistantOptions>();
        return options.IsEnabled
            ? new OpenAiAssistantModel(
                new HttpClient(),
                options.ApiKey!,
                options.Model,
                provider.GetRequiredService<ILogger<OpenAiAssistantModel>>(),
                provider.GetRequiredService<SecretRedactor>())
            : new UnavailableAssistantModel();
    }
}
