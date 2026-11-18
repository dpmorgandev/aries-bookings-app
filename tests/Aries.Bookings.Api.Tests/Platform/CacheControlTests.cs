using System.Net;
using System.Net.Http.Json;
using System.Text;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>Every <c>/api/...</c> response, success or problem, carries <c>Cache-Control: no-store</c>.</summary>
public sealed class CacheControlTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static void AssertNoStore(HttpResponseMessage response, HttpStatusCode expectedStatus)
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore == true, $"Expected Cache-Control: no-store on {(int)response.StatusCode}.");
    }

    [Fact]
    public async Task Sign_in_201_and_me_200_are_no_store()
    {
        var ct = TestContext.Current.CancellationToken;
        var user = factory.NewUser(Role.Member);
        await factory.InsertUserAsync(user, ct);

        var signIn = await factory.CreateClient().PostAsJsonAsync("/api/sessions", new { email = user.Email, password = user.Password }, ct);
        AssertNoStore(signIn, HttpStatusCode.Created);
        var token = Json.String(await Json.ReadAsync(signIn, ct), "accessToken")!;
        var me = await factory.CreateClientWithToken(token).GetAsync("/api/me", ct);

        AssertNoStore(me, HttpStatusCode.OK);
    }

    [Fact]
    public async Task Unauthenticated_401_is_no_store()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/api/me", ct);

        AssertNoStore(response, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Shape_error_400_is_no_store()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().PostAsync(
            "/api/sessions", new StringContent("""{"email":"a@example.org","password":"x","extra":1}""", Encoding.UTF8, "application/json"), ct);

        AssertNoStore(response, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Demo_accounts_200_is_no_store()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/api/demo-accounts", ct);

        AssertNoStore(response, HttpStatusCode.OK);
    }

    [Fact]
    public async Task Unknown_api_path_404_is_no_store()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SignInAs(Role.Member);

        var response = await member.Client.GetAsync("/api/no-such-collection", ct);

        AssertNoStore(response, HttpStatusCode.NotFound);
    }
}
