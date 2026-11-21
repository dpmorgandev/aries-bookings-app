using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Utilisation;

/// <summary>
/// The F6 routes in the OpenAPI document (api-contract C10.2; lesson F3/12): each with every status it returns, 401 and
/// 403 included, and the 400 and 403 as <c>application/problem+json</c>.
/// </summary>
public sealed class OpenApiUtilisationAndActivityTests(ApiFactory factory) : IClassFixture<ApiFactory>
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

    private static void AssertStatuses(JsonElement document, string path, params string[] statuses)
    {
        var declared = Responses(document, path, "get").EnumerateObject().Select(response => response.Name).ToHashSet();
        Assert.All(statuses, status => Assert.True(declared.Contains(status), $"GET {path} does not declare {status}."));
    }

    private static void AssertProblemContent(JsonElement document, string path, string status)
    {
        var responses = Responses(document, path, "get");
        Assert.True(Json.Has(responses, status), $"GET {path} does not declare {status}.");
        var response = Json.Property(responses, status);
        Assert.True(
            Json.Has(response, "content") && Json.Has(Json.Property(response, "content"), Problem.MediaType),
            $"GET {path} {status} does not declare {Problem.MediaType} content.");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "UTIL-1")]
    [Trait("Rule", "UTIL-3")]
    public async Task OpenApi_lists_the_utilisation_and_insights_routes_with_their_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/utilisation", "200", "400", "401", "403");
        AssertStatuses(document, "/api/utilisation/insights", "200", "400", "401", "403");
        AssertProblemContent(document, "/api/utilisation", "400");
        AssertProblemContent(document, "/api/utilisation/insights", "403");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "AUDIT-2")]
    public async Task OpenApi_lists_the_activity_entries_route_with_its_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/activity-entries", "200", "400", "401", "403");
        AssertProblemContent(document, "/api/activity-entries", "403");
    }
}
