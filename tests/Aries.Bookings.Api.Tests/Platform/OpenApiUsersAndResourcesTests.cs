using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// The F3 routes in the OpenAPI document (api-contract C7, C10.2): each with every status it returns, 401 and 403
/// included, and the <c>Idempotency-Key</c> header declared on the two F3 create operations only (C11.8).
/// </summary>
public sealed class OpenApiUsersAndResourcesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<JsonElement> DocumentAsync(CancellationToken ct)
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json", ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Json.ReadAsync(response, ct);
    }

    private static JsonElement Operation(JsonElement document, string path, string method)
    {
        var paths = Json.Property(document, "paths");
        Assert.True(Json.Has(paths, path), $"OpenAPI has no path {path}.");
        var item = Json.Property(paths, path);
        Assert.True(Json.Has(item, method), $"OpenAPI has no {method.ToUpperInvariant()} {path}.");
        return Json.Property(item, method);
    }

    private static void AssertStatuses(JsonElement document, string path, string method, params string[] statuses)
    {
        var declared = Json.Property(Operation(document, path, method), "responses").EnumerateObject().Select(response => response.Name).ToHashSet();
        Assert.All(statuses, status => Assert.True(declared.Contains(status), $"{method.ToUpperInvariant()} {path} does not declare {status}."));
    }

    private static JsonElement Responses(JsonElement document, string path, string method) =>
        Json.Property(Operation(document, path, method), "responses");

    private static void AssertProblemContent(JsonElement document, string path, string method, string status)
    {
        var responses = Responses(document, path, method);
        Assert.True(Json.Has(responses, status), $"{method.ToUpperInvariant()} {path} does not declare {status}.");
        var response = Json.Property(responses, status);
        Assert.True(Json.Has(response, "content"), $"{method.ToUpperInvariant()} {path} {status} declares no content.");
        Assert.True(
            Json.Has(Json.Property(response, "content"), Problem.MediaType),
            $"{method.ToUpperInvariant()} {path} {status} does not declare {Problem.MediaType} content.");
    }

    private static bool DeclaresIdempotencyKey(JsonElement document, string path, string method)
    {
        var operation = Operation(document, path, method);
        return Json.Has(operation, "parameters") && Json.Array(operation, "parameters").Any(parameter =>
            Json.String(parameter, "in") == "header" && Json.String(parameter, "name") == Http.IdempotencyKey);
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "USER-1")]
    [Trait("Rule", "USER-3")]
    public async Task OpenApi_lists_each_users_route_with_its_statuses()
    {
        var document = await DocumentAsync(TestContext.Current.CancellationToken);

        AssertStatuses(document, "/api/users", "get", "200", "400", "401", "403");
        AssertStatuses(document, "/api/users", "post", "201", "400", "401", "403", "409", "422");
        AssertStatuses(document, "/api/users/{id}", "get", "200", "401", "403", "404");
        AssertStatuses(document, "/api/users/{id}", "put", "200", "400", "401", "403", "404", "409", "422");
        AssertStatuses(document, "/api/users/{id}/deactivation", "post", "200", "400", "401", "403", "404", "409", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "RES-1")]
    [Trait("Rule", "RES-2")]
    public async Task OpenApi_lists_each_resources_route_with_its_statuses()
    {
        var document = await DocumentAsync(TestContext.Current.CancellationToken);

        AssertStatuses(document, "/api/resources", "post", "201", "400", "401", "403", "409", "422");
        AssertStatuses(document, "/api/resources/{id}", "get", "200", "401", "404");
        AssertStatuses(document, "/api/resources/{id}", "put", "200", "400", "401", "403", "404", "409", "422");
        AssertStatuses(document, "/api/resources/{id}/retirement", "post", "200", "400", "401", "403", "404", "409");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "USER-1")]
    public async Task OpenApi_declares_PUT_users_id_422_as_problem_json_like_its_409()
    {
        var document = await DocumentAsync(TestContext.Current.CancellationToken);

        AssertProblemContent(document, "/api/users/{id}", "put", "409");
        AssertProblemContent(document, "/api/users/{id}", "put", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "USER-3")]
    public async Task OpenApi_declares_POST_users_id_deactivation_422_as_problem_json_like_its_409()
    {
        var document = await DocumentAsync(TestContext.Current.CancellationToken);

        AssertProblemContent(document, "/api/users/{id}/deactivation", "post", "409");
        AssertProblemContent(document, "/api/users/{id}/deactivation", "post", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "RES-1")]
    public async Task OpenApi_declares_no_422_on_POST_resources_id_retirement()
    {
        var document = await DocumentAsync(TestContext.Current.CancellationToken);

        Assert.False(
            Json.Has(Responses(document, "/api/resources/{id}/retirement", "post"), "422"),
            "POST /api/resources/{id}/retirement declares 422, which it never sends.");
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task OpenApi_declares_the_Idempotency_Key_header_on_POST_users_and_POST_resources()
    {
        var document = await DocumentAsync(TestContext.Current.CancellationToken);

        Assert.True(DeclaresIdempotencyKey(document, "/api/users", "post"), "POST /api/users declares no Idempotency-Key header.");
        Assert.True(DeclaresIdempotencyKey(document, "/api/resources", "post"), "POST /api/resources declares no Idempotency-Key header.");
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task OpenApi_declares_no_Idempotency_Key_header_on_the_F3_updates_and_actions()
    {
        var document = await DocumentAsync(TestContext.Current.CancellationToken);

        Assert.False(DeclaresIdempotencyKey(document, "/api/users/{id}", "put"));
        Assert.False(DeclaresIdempotencyKey(document, "/api/users/{id}/deactivation", "post"));
        Assert.False(DeclaresIdempotencyKey(document, "/api/resources/{id}", "put"));
        Assert.False(DeclaresIdempotencyKey(document, "/api/resources/{id}/retirement", "post"));
    }
}
