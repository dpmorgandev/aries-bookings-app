using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// API-1 (api-contract C7, C10.2; testing C6): the OpenAPI document and the Scalar page are public, and the document
/// lists every [F2] route with each status it returns.
/// </summary>
public sealed class OpenApiDocumentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<JsonElement> DocumentAsync(CancellationToken ct)
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json", ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Json.ReadAsync(response, ct);
    }

    private static void AssertOperation(JsonElement document, string path, string method, params string[] statuses)
    {
        var paths = Json.Property(document, "paths");
        Assert.True(Json.Has(paths, path), $"OpenAPI has no path {path}.");
        var item = Json.Property(paths, path);
        Assert.True(Json.Has(item, method), $"OpenAPI has no {method.ToUpperInvariant()} {path}.");
        var responses = Json.Property(Json.Property(item, method), "responses");
        var declared = responses.EnumerateObject().Select(response => response.Name).ToHashSet();
        Assert.All(statuses, status => Assert.Contains(status, declared));
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public async Task OpenApi_document_is_200_without_a_token()
    {
        var ct = TestContext.Current.CancellationToken;

        var document = await DocumentAsync(ct);

        Assert.StartsWith("3.", Json.String(document, "openapi"));
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public async Task Scalar_reference_at_docs_is_200_without_a_token()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/docs", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public async Task OpenApi_lists_each_F2_route_with_its_statuses()
    {
        var ct = TestContext.Current.CancellationToken;

        var document = await DocumentAsync(ct);

        AssertOperation(document, "/api/sessions", "post", "201", "400", "401", "429");
        AssertOperation(document, "/api/demo-accounts", "get", "200", "404");
        AssertOperation(document, "/api/demo-sessions", "post", "201", "400", "404", "429");
        AssertOperation(document, "/api/me", "get", "200", "401");
        AssertOperation(document, "/api/resources", "get", "200", "400", "401");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public async Task OpenApi_declares_a_bearer_security_scheme()
    {
        var ct = TestContext.Current.CancellationToken;

        var document = await DocumentAsync(ct);

        var schemes = Json.Property(Json.Property(document, "components"), "securitySchemes");
        Assert.Contains(schemes.EnumerateObject(), scheme =>
            string.Equals(Json.String(scheme.Value, "type"), "http", StringComparison.OrdinalIgnoreCase)
            && string.Equals(Json.String(scheme.Value, "scheme"), "bearer", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public async Task OpenApi_leaves_out_health()
    {
        var ct = TestContext.Current.CancellationToken;

        var document = await DocumentAsync(ct);

        var paths = Json.Property(document, "paths").EnumerateObject().Select(path => path.Name).ToList();
        Assert.NotEmpty(paths);
        Assert.DoesNotContain(paths, path => path.StartsWith("/health", StringComparison.Ordinal));
    }
}
