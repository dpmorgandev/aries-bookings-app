using System.Net;
using System.Text;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// Finding F3/1 (web-architecture C10, testing C6): the built app's files are served as themselves, client routes get
/// <c>index.html</c>, and an unknown <c>/api/...</c> path gets the API's 404 problem, never <c>index.html</c>. Without
/// the first, Angular never boots and the demo picker (USER-2) never renders.
/// </summary>
public sealed class SpaStaticFilesTests(WebRootApiFactory factory) : IClassFixture<WebRootApiFactory>
{
    private static readonly string[] JavaScriptTypes = ["text/javascript", "application/javascript"];

    private async Task AssertServedAsItselfAsync(string path, string expectedText, string[] expectedTypes)
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync(path, ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var mediaType = response.Content.Headers.ContentType?.MediaType;
        Assert.NotEqual("text/html", mediaType);
        Assert.Contains(mediaType, expectedTypes);
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        Assert.DoesNotContain("<app-root>", Encoding.UTF8.GetString(bytes), StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetBytes(expectedText), bytes);
    }

    private async Task AssertIndexHtmlAsync(string path)
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync(path, ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync(ct);
        Assert.Contains("<app-root>", body, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Anonymous_get_of_a_hashed_js_bundle_returns_the_file_as_javascript_not_index_html() =>
        await AssertServedAsItselfAsync(
            "/" + WebRootApiFactory.BundleFile, WebRootApiFactory.BundleText, JavaScriptTypes);

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Anonymous_get_of_a_hashed_css_file_returns_the_file_as_css_not_index_html() =>
        await AssertServedAsItselfAsync(
            "/" + WebRootApiFactory.StylesFile, WebRootApiFactory.StylesText, ["text/css"]);

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Anonymous_get_of_the_sign_in_client_route_returns_index_html() =>
        await AssertIndexHtmlAsync("/sign-in");

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Anonymous_get_of_a_nested_client_route_returns_index_html() =>
        await AssertIndexHtmlAsync("/admin/users");

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Signed_in_get_of_an_unknown_api_path_is_a_404_problem_not_index_html()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/nothing-here", ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        Assert.DoesNotContain("<app-root>", body, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Anonymous_get_of_an_unknown_api_path_is_a_401_problem_not_index_html()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/api/nothing-here", ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
        var body = await response.Content.ReadAsStringAsync(ct);
        Assert.DoesNotContain("<app-root>", body, StringComparison.Ordinal);
    }
}
