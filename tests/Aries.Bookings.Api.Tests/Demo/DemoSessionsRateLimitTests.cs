using System.Net;
using System.Net.Http.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Demo;

/// <summary>Api-contract C3.8: <c>POST /api/demo-sessions</c> allows 10 a minute per client IP, then 429.</summary>
public sealed class DemoSessionsRateLimitTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Eleventh_demo_sign_in_within_a_minute_is_429_rate_limited_with_Retry_After()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();
        var attempt = new { userId = new Guid("0193b2c0-0000-7000-8000-0000000007ff") };

        for (var i = 1; i <= 10; i++)
        {
            var allowed = await client.PostAsJsonAsync("/api/demo-sessions", attempt, ct);
            Assert.Equal(HttpStatusCode.NotFound, allowed.StatusCode);
        }

        var limited = await client.PostAsJsonAsync("/api/demo-sessions", attempt, ct);

        var body = await Problem.AssertAsync(limited, HttpStatusCode.TooManyRequests, ct);
        Assert.Equal("/problems/rate-limited", Json.String(body, "type"));
        Assert.NotNull(limited.Headers.RetryAfter);
    }
}
