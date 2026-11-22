using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Bug 3, item 14 (AGENT-6; assistant C8.1, architecture C10): the OpenAI key never prints. <see cref="AssistantOptions"/>
/// was a positional record holding <c>ApiKey</c>, so its compiler-written <c>ToString()</c>, and so any log line or
/// message that formats the options, carried the key. The key here is the factory's fake one, made at run time
/// (<see cref="TestSecrets.NewApiKey"/>), never a literal.
/// </summary>
public sealed class AssistantOptionsKeyTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    [Fact]
    [Trait("Rule", "AGENT-6")]
    public void The_apps_assistant_options_print_without_the_key()
    {
        var options = factory.Services.GetRequiredService<AssistantOptions>();

        Assert.True(options.IsEnabled, "The factory configures a key, so the options hold it.");
        Assert.DoesNotContain(factory.ApiKey, options.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain(factory.ApiKey, $"Assistant options: {options}", StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public void The_limits_that_hold_the_options_print_without_the_key()
    {
        using var scope = factory.Services.CreateScope();

        var limits = scope.ServiceProvider.GetRequiredService<AssistantLimits>();

        Assert.DoesNotContain(factory.ApiKey, limits.ToString() ?? string.Empty, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public void The_OpenAI_model_that_holds_the_key_prints_without_it()
    {
        var key = TestSecrets.NewApiKey();
        using var client = new HttpClient();

        var model = new OpenAiAssistantModel(client, key, AssistantOptions.DefaultModel, NullLogger<OpenAiAssistantModel>.Instance, new SecretRedactor([key]));

        Assert.DoesNotContain(key, model.ToString() ?? string.Empty, StringComparison.Ordinal);
    }
}
