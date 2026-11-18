using System.Net;
using System.Net.Http.Headers;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Me;

/// <summary><c>GET /api/me</c> (api-contract C8.1): any signed-in user; 401 without a valid token (C3.4).</summary>
public sealed class MeEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    [Trait("Rule", "USER-2")]
    [Trait("Rule", "API-2")]
    public async Task Me_without_a_token_is_401_unauthenticated_naming_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/api/me", ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Me_with_a_malformed_token_is_401_unauthenticated_naming_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not-a-jwt");

        var response = await client.GetAsync("/api/me", ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Me_returns_the_signed_in_member_with_the_driver_flag_as_isDriver()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000801"))
            .WithName("Ula Brandt").WithEmail("ula.brandt@example.org").WithFlags("driver").Build();
        var signedIn = await factory.SignInAs(member);

        await ReadBack.AssertMeAsync(signedIn.Client, member, ct);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Me_returns_the_signed_in_admin_with_role_Admin()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000802"))
            .WithName("Greta Vale").WithEmail("greta.vale@example.org").WithRole(Role.Admin).Build();
        var signedIn = await factory.SignInAs(admin);

        await ReadBack.AssertMeAsync(signedIn.Client, admin, ct);
    }
}
