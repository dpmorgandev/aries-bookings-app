using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// The F8 routes in the OpenAPI document (api-contract C7, C10.2; lesson F7/2): <c>POST /api/bookings/{id}/check-in</c>
/// and <c>GET /api/bookings/{id}/calendar-invite</c>, each with exactly its C8.6 statuses plus C3's 401, every refusal
/// as <c>application/problem+json</c>, the invite's 200 as <c>text/calendar</c>, and no <c>Idempotency-Key</c> header
/// on either (C11.1 names the only routes that read it).
/// </summary>
public sealed class OpenApiCheckInAndInviteTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string CheckIn = "/api/bookings/{id}/check-in";
    private const string Invite = "/api/bookings/{id}/calendar-invite";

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

    private static IReadOnlyList<string> DeclaredStatuses(JsonElement document, string path, string method) =>
        [.. Responses(document, path, method).EnumerateObject().Select(response => response.Name).Order(StringComparer.Ordinal)];

    private static IReadOnlyList<string> ContentTypes(JsonElement document, string path, string method, string status)
    {
        var responses = Responses(document, path, method);
        Assert.True(Json.Has(responses, status), $"{method.ToUpperInvariant()} {path} does not declare {status}.");
        var response = Json.Property(responses, status);
        Assert.True(Json.Has(response, "content"), $"{method.ToUpperInvariant()} {path} {status} declares no content.");
        return [.. Json.Property(response, "content").EnumerateObject().Select(content => content.Name)];
    }

    private static bool DeclaresIdempotencyKey(JsonElement document, string path, string method)
    {
        var operation = Operation(document, path, method);
        return Json.Has(operation, "parameters") && Json.Array(operation, "parameters").Any(parameter =>
            Json.String(parameter, "in") == "header" && Json.String(parameter, "name") == Http.IdempotencyKey);
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "BOOK-7")]
    public async Task OpenApi_lists_POST_check_in_with_exactly_200_401_403_404_409_422()
    {
        var document = await DocumentAsync();

        Assert.Equal(["200", "401", "403", "404", "409", "422"], DeclaredStatuses(document, CheckIn, "post"));
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "BOOK-7")]
    public async Task OpenApi_declares_the_check_in_200_as_a_json_Booking_and_its_refusals_as_problem_json()
    {
        var document = await DocumentAsync();

        Assert.Contains("application/json", ContentTypes(document, CheckIn, "post", "200"));
        Assert.All(["401", "403", "404", "409", "422"], status => Assert.Contains(Problem.MediaType, ContentTypes(document, CheckIn, "post", status)));
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "BOOK-8")]
    public async Task OpenApi_lists_GET_calendar_invite_with_exactly_200_401_403_404()
    {
        var document = await DocumentAsync();

        Assert.Equal(["200", "401", "403", "404"], DeclaredStatuses(document, Invite, "get"));
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "BOOK-8")]
    public async Task OpenApi_declares_the_invite_200_as_text_calendar_only_and_its_refusals_as_problem_json()
    {
        var document = await DocumentAsync();

        Assert.Equal(["text/calendar"], ContentTypes(document, Invite, "get", "200"));
        Assert.All(["401", "403", "404"], status => Assert.Contains(Problem.MediaType, ContentTypes(document, Invite, "get", status)));
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task OpenApi_declares_no_Idempotency_Key_header_on_check_in_or_the_invite()
    {
        var document = await DocumentAsync();

        Assert.False(DeclaresIdempotencyKey(document, CheckIn, "post"), "POST check-in reads no Idempotency-Key (C11.1).");
        Assert.False(DeclaresIdempotencyKey(document, Invite, "get"), "GET calendar-invite reads no Idempotency-Key (C11.1).");
    }
}
