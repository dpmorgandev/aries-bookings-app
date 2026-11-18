using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Idempotency;

/// <summary>
/// API-5 expiry (testing C6, data-model C12): a stored response is kept 24 h, then the key is forgotten. Its own class,
/// because it moves the factory's clock (and so outlives the first token, which lasts 8 h).
/// </summary>
public sealed class IdempotencyExpiryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    [Trait("Rule", "API-5")]
    [Trait("Rule", "USER-1")]
    public async Task Same_key_and_body_24_h_1_min_later_is_treated_as_new_and_refused_409_USER_1()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new { name = "Bea Lorne", email = "bea.lorne@example.org", role = "Member", isDriver = false };
        var first = await Http.PostAsync(admin.Client, "/api/users", body, ct, idempotencyKey: "f3-expiry-1");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        factory.Clock.Advance(TimeSpan.FromHours(24) + TimeSpan.FromMinutes(1));
        var again = await factory.SignInAgainAs(admin.User);
        var second = await Http.PostAsync(again, "/api/users", body, ct, idempotencyKey: "f3-expiry-1");

        var problem = await Problem.AssertRuleAsync(second, HttpStatusCode.Conflict, "USER-1", ct);
        Problem.AssertWords(problem, SignedWords.EmailAlreadyUsedTitle, SignedWords.EmailAlreadyUsed("bea.lorne@example.org"));
        Assert.False(Http.IsReplay(second));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("bea.lorne@example.org", ct));
    }
}
