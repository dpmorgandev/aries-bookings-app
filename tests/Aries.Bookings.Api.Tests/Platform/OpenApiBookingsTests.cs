using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// The F4 routes in the OpenAPI document (api-contract C7, C10.2; lesson F3/12): each with every status it returns,
/// 401 and 403 included; refusals as <c>application/problem+json</c>; the <c>Idempotency-Key</c> header declared on
/// <c>POST /api/bookings</c> and the blocks create only (C11.1, C11.8).
/// </summary>
public sealed class OpenApiBookingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<JsonElement> DocumentAsync()
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Json.ReadAsync(response, Ct);
    }

    private static JsonElement Operation(JsonElement document, string path, string method)
    {
        var paths = Json.Property(document, "paths");
        Assert.True(Json.Has(paths, path), $"OpenAPI has no path {path}.");
        var item = Json.Property(paths, path);
        Assert.True(Json.Has(item, method), $"OpenAPI has no {method.ToUpperInvariant()} {path}.");
        return Json.Property(item, method);
    }

    private static JsonElement Responses(JsonElement document, string path, string method) =>
        Json.Property(Operation(document, path, method), "responses");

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
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-6")]
    public async Task OpenApi_lists_each_bookings_route_with_its_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/bookings", "get", "200", "400", "401", "403");
        AssertStatuses(document, "/api/bookings", "post", "201", "400", "401", "404", "409", "422");
        AssertStatuses(document, "/api/bookings/{id}", "get", "200", "401", "403", "404");
        AssertStatuses(document, "/api/bookings/{id}", "put", "200", "400", "401", "403", "404", "409", "422");
        AssertStatuses(document, "/api/bookings/{id}/cancellation", "post", "200", "400", "401", "403", "404", "409", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "RES-3")]
    public async Task OpenApi_lists_GET_availability_with_its_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/availability", "get", "200", "400", "401");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "RES-5")]
    public async Task OpenApi_lists_POST_resources_id_blocks_with_its_statuses()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, "/api/resources/{id}/blocks", "post", "201", "400", "401", "403", "404", "409", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "BOOK-1")]
    public async Task OpenApi_declares_the_bookings_409_and_422_as_problem_json()
    {
        var document = await DocumentAsync();

        AssertProblemContent(document, "/api/bookings", "post", "409");
        AssertProblemContent(document, "/api/bookings", "post", "422");
        AssertProblemContent(document, "/api/bookings/{id}", "put", "409");
        AssertProblemContent(document, "/api/bookings/{id}", "put", "422");
        AssertProblemContent(document, "/api/bookings/{id}/cancellation", "post", "409");
        AssertProblemContent(document, "/api/bookings/{id}/cancellation", "post", "422");
        AssertProblemContent(document, "/api/resources/{id}/blocks", "post", "409");
        AssertProblemContent(document, "/api/resources/{id}/blocks", "post", "422");
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task OpenApi_declares_the_Idempotency_Key_header_on_POST_bookings_and_POST_blocks()
    {
        var document = await DocumentAsync();

        Assert.True(DeclaresIdempotencyKey(document, "/api/bookings", "post"), "POST /api/bookings declares no Idempotency-Key header.");
        Assert.True(
            DeclaresIdempotencyKey(document, "/api/resources/{id}/blocks", "post"), "POST /api/resources/{id}/blocks declares no Idempotency-Key header.");
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task OpenApi_declares_no_Idempotency_Key_header_on_the_booking_change_and_cancellation()
    {
        var document = await DocumentAsync();

        Assert.False(DeclaresIdempotencyKey(document, "/api/bookings/{id}", "put"));
        Assert.False(DeclaresIdempotencyKey(document, "/api/bookings/{id}/cancellation", "post"));
    }
}
