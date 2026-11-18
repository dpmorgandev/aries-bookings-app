using System.Net;
using System.Net.Http.Json;
using System.Text;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Sessions;

/// <summary>
/// <c>POST /api/sessions</c> (api-contract C8.1, architecture C9). The route is rate-limited to 10 a minute per
/// client, so this class sends at most 9 sign-in requests in total.
/// </summary>
public sealed class SessionsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static StringContent RawJson(string json) => new(json, Encoding.UTF8, "application/json");

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_with_the_right_password_is_201_with_a_session_for_that_user()
    {
        var ct = TestContext.Current.CancellationToken;
        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000501"))
            .WithName("Ines Okoro").WithEmail("ines.okoro@example.org")
            .WithRole(Role.Admin).WithFlags("driver").Build();
        await factory.InsertUserAsync(user, ct);

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/sessions", new { email = "ines.okoro@example.org", password = user.Password }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var session = await Json.ReadAsync(response, ct);
        var token = Json.String(session, "accessToken");
        Assert.NotNull(token);
        Assert.Equal(3, token.Split('.').Length);
        Assert.Equal("2026-11-24T17:00:00Z", Json.String(session, "expiresAt"));
        ReadBack.AssertUser(Json.Property(session, "user"), user);
        await ReadBack.AssertMeAsync(factory.CreateClientWithToken(token), user, ct);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_matches_the_email_ignoring_case_and_surrounding_spaces()
    {
        var ct = TestContext.Current.CancellationToken;
        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000502"))
            .WithName("Theo Marsh").WithEmail("theo.marsh@example.org").Build();
        await factory.InsertUserAsync(user, ct);

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/sessions", new { email = "  Theo.Marsh@Example.ORG ", password = user.Password }, ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        ReadBack.AssertUser(Json.Property(await Json.ReadAsync(response, ct), "user"), user);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    [Trait("Rule", "API-2")]
    public async Task Sign_in_with_a_wrong_password_is_401_naming_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000503"))
            .WithEmail("wren.adler@example.org").Build();
        await factory.InsertUserAsync(user, ct);

        // Her own password in the wrong case: TestSecrets always puts in an upper-case letter, so this differs.
        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/sessions", new { email = "wren.adler@example.org", password = user.Password.ToLowerInvariant() }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_with_an_unknown_email_gets_the_same_401_body_as_a_wrong_password()
    {
        var ct = TestContext.Current.CancellationToken;
        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000504"))
            .WithEmail("odile.frey@example.org").Build();
        await factory.InsertUserAsync(user, ct);
        var client = factory.CreateClient();
        var notHerPassword = TestSecrets.NewPassword();

        var wrongPassword = await client.PostAsJsonAsync(
            "/api/sessions", new { email = "odile.frey@example.org", password = notHerPassword }, ct);
        var unknownEmail = await client.PostAsJsonAsync(
            "/api/sessions", new { email = "nobody.here@example.org", password = notHerPassword }, ct);

        var wrongBody = await Problem.AssertRuleAsync(wrongPassword, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        var unknownBody = await Problem.AssertRuleAsync(unknownEmail, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        Assert.Equal(Json.String(wrongBody, "title"), Json.String(unknownBody, "title"));
        Assert.Equal(Json.String(wrongBody, "detail"), Json.String(unknownBody, "detail"));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Sign_in_of_a_deactivated_user_gets_the_same_401_body_as_a_wrong_password()
    {
        var ct = TestContext.Current.CancellationToken;
        var user = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000505"))
            .WithEmail("pell.garner@example.org").Inactive().Build();
        await factory.InsertUserAsync(user, ct);
        var client = factory.CreateClient();

        var wrongPassword = await client.PostAsJsonAsync(
            "/api/sessions", new { email = "pell.garner@example.org", password = TestSecrets.NewPassword() }, ct);
        var deactivated = await client.PostAsJsonAsync(
            "/api/sessions", new { email = "pell.garner@example.org", password = user.Password }, ct);

        var wrongBody = await Problem.AssertRuleAsync(wrongPassword, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        var deactivatedBody = await Problem.AssertRuleAsync(deactivated, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        Assert.Equal(Json.String(wrongBody, "title"), Json.String(deactivatedBody, "title"));
        Assert.Equal(Json.String(wrongBody, "detail"), Json.String(deactivatedBody, "detail"));
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Sign_in_with_an_unknown_field_is_400_without_a_ruleId()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().PostAsync(
            "/api/sessions",
            RawJson($$"""{"email":"ines.okoro@example.org","password":"{{TestSecrets.NewPassword()}}","rememberMe":true}"""),
            ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "rememberMe"), $"errors{{}} should name rememberMe: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Sign_in_without_a_password_is_400_naming_the_password()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().PostAsync(
            "/api/sessions", RawJson("""{"email":"ines.okoro@example.org"}"""), ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "password"), $"errors{{}} should name password: {errors}");
    }
}
