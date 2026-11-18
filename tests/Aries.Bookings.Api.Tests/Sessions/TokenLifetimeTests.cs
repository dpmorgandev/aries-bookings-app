using System.Net;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Sessions;

/// <summary>
/// Architecture C9: tokens last <c>Auth:TokenHours</c> (8) with 1 minute of clock skew, read on the injected clock.
/// These tests advance <c>factory.Clock</c>, so they have their own class; each measures from the clock it reads.
/// </summary>
public sealed class TokenLifetimeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Token_still_works_7_hours_59_minutes_after_sign_in()
    {
        var ct = TestContext.Current.CancellationToken;
        var signedIn = await factory.SignInAs(Role.Member);

        factory.Clock.Advance(TimeSpan.FromHours(8) - TimeSpan.FromMinutes(1));
        var response = await signedIn.Client.GetAsync("/api/me", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Token_is_refused_8_hours_2_minutes_after_sign_in()
    {
        var ct = TestContext.Current.CancellationToken;
        var signedIn = await factory.SignInAs(Role.Member);

        factory.Clock.Advance(TimeSpan.FromHours(8) + TimeSpan.FromMinutes(2));
        var response = await signedIn.Client.GetAsync("/api/me", ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
    }
}
