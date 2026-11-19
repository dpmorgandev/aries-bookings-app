using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Errors;

/// <summary>
/// Finding F3/14 (api-contract C2.6) on the two F2 sign-in routes: an empty body or the text <c>null</c> is a refused
/// whole body, a 400 keyed exactly <c>$</c> (no <c>$.</c>, no <c>request</c>), and no token is issued. No one is signed
/// in. Both routes share the sign-in limit of 10 a minute (api-contract C3.8); this class sends 4 requests.
/// </summary>
public sealed class RefusedSignInBodyKeysTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string EmptyBody = "";
    private const string NullBody = "null";

    private async Task AssertSignInRefusedAsync(string path, string rawBody)
    {
        var ct = TestContext.Current.CancellationToken;
        await factory.AssertTableExistsAsync("users", ct);

        var response = await Http.SendRawJsonAsync(factory.CreateClient(), HttpMethod.Post, path, rawBody, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        TestContext.Current.TestOutputHelper?.WriteLine($"errors{{}} keys: [{string.Join(", ", Problem.Keys(errors))}]");
        Problem.AssertKeys(errors, "$");
        Assert.False(Json.Has(await Json.ReadAsync(response, ct), "accessToken"), "A refused sign-in issues no token.");
    }

    // F3-14.6 (sessions, empty body)
    [Fact]
    [Trait("Rule", "USER-2")]
    public Task Sign_in_with_an_empty_body_is_400_keyed_exactly_dollar_with_no_token() =>
        AssertSignInRefusedAsync("/api/sessions", EmptyBody);

    // F3-14.6 (sessions, body null)
    [Fact]
    [Trait("Rule", "USER-2")]
    public Task Sign_in_with_the_body_null_is_400_keyed_exactly_dollar_with_no_token() =>
        AssertSignInRefusedAsync("/api/sessions", NullBody);

    // F3-14.6 (demo-sessions, empty body)
    [Fact]
    [Trait("Rule", "USER-2")]
    public Task Demo_sign_in_with_an_empty_body_is_400_keyed_exactly_dollar_with_no_token() =>
        AssertSignInRefusedAsync("/api/demo-sessions", EmptyBody);

    // F3-14.6 (demo-sessions, body null)
    [Fact]
    [Trait("Rule", "USER-2")]
    public Task Demo_sign_in_with_the_body_null_is_400_keyed_exactly_dollar_with_no_token() =>
        AssertSignInRefusedAsync("/api/demo-sessions", NullBody);
}
