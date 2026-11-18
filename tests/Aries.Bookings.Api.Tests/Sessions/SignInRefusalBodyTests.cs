using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Sessions;

/// <summary>
/// F3/4 (api-contract C3.5): a refused <c>POST /api/sessions</c> answers 401 <c>/problems/unauthenticated</c>,
/// <c>ruleId: "USER-2"</c>, <c>detail: "Email or password not recognised"</c>, the signed sign-in screen's summary
/// title word for word, for an unknown email, a wrong password and a deactivated user alike. Runs on the real demo
/// seed (data-model C10): maya-chen is active, lucy-evans is deactivated, both with the run's seed password. The
/// route is rate-limited to 10 a minute per client; this class sends 4 sign-in requests.
/// </summary>
public sealed class SignInRefusalBodyTests(SeededApiFactory factory) : IClassFixture<SeededApiFactory>
{
    private const string RefusedDetail = "Email or password not recognised";
    private const string MayaEmail = "maya.chen@example.com";
    private const string LucyEmail = "lucy.evans@example.com";
    private const string NobodyEmail = "nobody@example.com";

    /// <summary>The seed password always holds an upper-case letter (TestSecrets), so its lower case is wrong.</summary>
    private string WrongPassword => factory.TestDemoPassword.ToLowerInvariant();

    private Task<HttpResponseMessage> SignInAsync(string email, string secret, CancellationToken ct) =>
        factory.CreateClient().PostAsJsonAsync("/api/sessions", new { email, password = secret }, ct);

    private static async Task<JsonElement> AssertRefusedAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var body = await Problem.AssertRuleAsync(
            response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        Assert.Equal("/api/sessions", Json.String(body, "instance"));
        Assert.Equal(RefusedDetail, Json.String(body, "detail"));
        return body;
    }

    /// <summary>Every member of the body but <c>traceId</c>, as name → raw JSON, in name order.</summary>
    private static List<KeyValuePair<string, string>> WithoutTraceId(JsonElement body) =>
        [.. body.EnumerateObject()
            .Where(member => member.Name != "traceId")
            .OrderBy(member => member.Name, StringComparer.Ordinal)
            .Select(member => KeyValuePair.Create(member.Name, member.Value.GetRawText()))];

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Active_user_with_a_wrong_password_is_401_with_the_detail_Email_or_password_not_recognised()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await SignInAsync(MayaEmail, WrongPassword, ct);

        await AssertRefusedAsync(response, ct);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_user_unknown_email_and_wrong_password_get_the_same_401_body_except_traceId()
    {
        var ct = TestContext.Current.CancellationToken;

        var deactivated = await SignInAsync(LucyEmail, factory.TestDemoPassword, ct);
        var unknownEmail = await SignInAsync(NobodyEmail, WrongPassword, ct);
        var wrongPassword = await SignInAsync(MayaEmail, WrongPassword, ct);

        var deactivatedBody = await AssertRefusedAsync(deactivated, ct);
        var unknownEmailBody = await AssertRefusedAsync(unknownEmail, ct);
        var wrongPasswordBody = await AssertRefusedAsync(wrongPassword, ct);
        Assert.Equal(WithoutTraceId(wrongPasswordBody), WithoutTraceId(deactivatedBody));
        Assert.Equal(WithoutTraceId(wrongPasswordBody), WithoutTraceId(unknownEmailBody));
    }
}
