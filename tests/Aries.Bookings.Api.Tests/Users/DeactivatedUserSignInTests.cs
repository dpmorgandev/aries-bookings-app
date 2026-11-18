using System.Net;
using System.Net.Http.Json;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// USER-3 (api-contract C3.5): once an admin deactivates a user, sign-in is 401 with the same body as a wrong password
/// (no account probing); a token issued before still reads.
/// </summary>
public sealed class DeactivatedUserSignInTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task DeactivateAsync(Guid userId, CancellationToken ct)
    {
        var admin = await factory.SharedAdminAsync();
        var response = await Http.PostAsync(admin.Client, $"/api/users/{userId}/deactivation", new { reason = "Left the company" }, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_user_signing_in_with_the_right_password_is_401_exactly_like_a_wrong_password()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SignInAs(Role.Member);
        await DeactivateAsync(member.User.Id, ct);

        var wrong = await factory.CreateClient().PostAsJsonAsync(
            "/api/sessions", new { email = member.User.Email, password = member.User.Password.ToLowerInvariant() }, ct);
        var deactivated = await factory.CreateClient().PostAsJsonAsync(
            "/api/sessions", new { email = member.User.Email, password = member.User.Password }, ct);

        var wrongBody = await Problem.AssertRuleAsync(wrong, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        var body = await Problem.AssertRuleAsync(deactivated, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        Assert.Equal(Json.String(wrongBody, "title"), Json.String(body, "title"));
        Assert.Equal(Json.String(wrongBody, "detail"), Json.String(body, "detail"));
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Token_issued_before_deactivation_still_reads_me_showing_active_false()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SignInAs(Role.Member);
        await DeactivateAsync(member.User.Id, ct);

        await ReadBack.AssertMeAsync(member.Client, member.User with { IsActive = false }, ct);
    }
}
