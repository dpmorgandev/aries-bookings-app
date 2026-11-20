using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// The F5 routes in the OpenAPI document (api-contract C10.2; lesson F3/12): each with every status it returns, 401
/// and 403 included, and the 409s and 422s as <c>application/problem+json</c>.
/// </summary>
public sealed class OpenApiConstraintsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<JsonElement> DocumentAsync()
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Json.ReadAsync(response, Ct);
    }

    private static JsonElement Responses(JsonElement document, string path, string method)
    {
        var paths = Json.Property(document, "paths");
        Assert.True(Json.Has(paths, path), $"OpenAPI has no path {path}.");
        var item = Json.Property(paths, path);
        Assert.True(Json.Has(item, method), $"OpenAPI has no {method.ToUpperInvariant()} {path}.");
        return Json.Property(Json.Property(item, method), "responses");
    }

    private static void AssertStatuses(JsonElement document, string path, string method, params string[] statuses)
    {
        var declared = Responses(document, path, method).EnumerateObject().Select(response => response.Name).ToHashSet();
        Assert.All(statuses, status => Assert.True(declared.Contains(status), $"{method.ToUpperInvariant()} {path} does not declare {status}."));
    }

    private static void AssertProblemContent(JsonElement document, string path, string method, string status)
    {
        var responses = Responses(document, path, method);
        Assert.True(Json.Has(responses, status), $"{method.ToUpperInvariant()} {path} does not declare {status}.");
        var response = Json.Property(responses, status);
        Assert.True(
            Json.Has(response, "content") && Json.Has(Json.Property(response, "content"), Problem.MediaType),
            $"{method.ToUpperInvariant()} {path} {status} does not declare {Problem.MediaType} content.");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-11")]
    public async Task OpenApi_lists_the_rules_constraints_and_preview_routes_with_their_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/resources/{id}/rules", "get", "200", "401", "404");
        AssertStatuses(document, "/api/resources/{id}/constraints", "get", "200", "401", "403", "404");
        AssertStatuses(document, "/api/resources/{id}/constraints", "put", "200", "400", "401", "403", "404", "422");
        AssertStatuses(document, "/api/resource-types/{type}/constraints", "get", "200", "401", "403", "404");
        AssertStatuses(document, "/api/resource-types/{type}/constraints", "put", "200", "400", "401", "403", "404", "422");
        AssertStatuses(document, "/api/resources/{id}/constraint-previews", "post", "200", "400", "401", "403", "404", "422");
        AssertProblemContent(document, "/api/resources/{id}/constraints", "put", "422");
        AssertProblemContent(document, "/api/resources/{id}/constraint-previews", "post", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "CON-10")]
    [Trait("Rule", "CON-11")]
    public async Task OpenApi_lists_the_type_rules_and_type_preview_routes_with_their_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/resource-types/{type}/rules", "get", "200", "401", "404");
        AssertStatuses(document, "/api/resource-types/{type}/constraint-previews", "post", "200", "400", "401", "403", "404", "422");
        AssertProblemContent(document, "/api/resource-types/{type}/constraint-previews", "post", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "RES-4")]
    public async Task OpenApi_lists_the_catering_item_routes_with_their_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/catering-items", "get", "200", "401");
        AssertStatuses(document, "/api/catering-items", "post", "201", "400", "401", "403");
        AssertStatuses(document, "/api/catering-items/{id}", "put", "200", "400", "401", "403", "404");
        AssertStatuses(document, "/api/catering-items/{id}/retirement", "post", "200", "400", "401", "403", "404", "409");
        AssertProblemContent(document, "/api/catering-items/{id}/retirement", "post", "409");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "CON-9")]
    public async Task OpenApi_lists_the_approval_and_rejection_routes_with_their_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/bookings/{id}/approval", "post", "200", "400", "401", "403", "404", "409");
        AssertStatuses(document, "/api/bookings/{id}/rejection", "post", "200", "400", "401", "403", "404", "409");
        AssertProblemContent(document, "/api/bookings/{id}/approval", "post", "409");
        AssertProblemContent(document, "/api/bookings/{id}/rejection", "post", "409");
    }
}
