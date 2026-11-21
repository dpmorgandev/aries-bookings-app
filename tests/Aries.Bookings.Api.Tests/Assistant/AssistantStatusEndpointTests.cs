using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// <c>GET /api/assistant/status</c> with a key configured (assistant C6, C8.1; AGENT-6): 200 <c>{enabled, model,
/// reason}</c> and nothing else, so the key never leaves the server; 401 without a token.
/// </summary>
public sealed class AssistantStatusEndpointTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task With_a_key_the_status_is_enabled_names_gpt_6_luna_and_carries_nothing_else()
    {
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync(AssistantApi.StatusPath, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var text = await response.Content.ReadAsStringAsync(Ct);
        var body = await Json.ReadAsync(response, Ct);
        Assert.Equal(["enabled", "model", "reason"], AssistantApi.Fields(body));
        Assert.True(Json.Property(body, "enabled").GetBoolean());
        Assert.Equal("gpt-6-luna", Json.String(body, "model"));
        Assert.Null(Json.String(body, "reason"));
        Assert.DoesNotContain(factory.ApiKey, text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task The_status_without_a_token_is_401_USER_2()
    {
        var response = await factory.CreateClient().GetAsync(AssistantApi.StatusPath, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }
}
