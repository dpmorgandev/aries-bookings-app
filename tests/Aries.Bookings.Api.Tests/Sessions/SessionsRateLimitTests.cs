using System.Net;
using System.Net.Http.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Sessions;

/// <summary>Api-contract C3.8: <c>POST /api/sessions</c> allows 10 a minute per client IP, then 429.</summary>
public sealed class SessionsRateLimitTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Eleventh_sign_in_within_a_minute_is_429_rate_limited_with_Retry_After()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();
        var attempt = new { email = "nobody.here@example.org", password = TestSecrets.NewPassword() };

        for (var i = 1; i <= 10; i++)
        {
            var allowed = await client.PostAsJsonAsync("/api/sessions", attempt, ct);
            Assert.Equal(HttpStatusCode.Unauthorized, allowed.StatusCode);
        }

        var limited = await client.PostAsJsonAsync("/api/sessions", attempt, ct);

        var body = await Problem.AssertAsync(limited, HttpStatusCode.TooManyRequests, ct);
        Assert.Equal("/problems/rate-limited", Json.String(body, "type"));
        Assert.NotNull(limited.Headers.RetryAfter);
    }
}
