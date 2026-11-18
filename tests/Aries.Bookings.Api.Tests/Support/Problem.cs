using System.Net;
using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>API-2 assertions: status first, then the problem body (testing C2).</summary>
public static class Problem
{
    public const string MediaType = "application/problem+json";

    /// <summary>Status, media type, <c>status</c>, <c>traceId</c> and <c>instance</c> (= the request path).</summary>
    public static async Task<JsonElement> AssertAsync(HttpResponseMessage response, HttpStatusCode status, CancellationToken ct)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(MediaType, response.Content.Headers.ContentType?.MediaType);
        var body = await Json.ReadAsync(response, ct);
        Assert.Equal((int)status, Json.Property(body, "status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(Json.String(body, "traceId")), "Every problem carries a traceId (API-2).");
        Assert.Equal(response.RequestMessage!.RequestUri!.AbsolutePath, Json.String(body, "instance"));
        return body;
    }

    /// <summary>A rule problem: also <c>ruleId</c> and <c>type</c> = <c>/problems/{rule-id-lowercase}</c> unless given.</summary>
    public static async Task<JsonElement> AssertRuleAsync(
        HttpResponseMessage response, HttpStatusCode status, string ruleId, CancellationToken ct, string? type = null)
    {
        var body = await AssertAsync(response, status, ct);
        Assert.Equal(ruleId, Json.String(body, "ruleId"));
        Assert.Equal(type ?? "/problems/" + ruleId.ToLowerInvariant(), Json.String(body, "type"));
        Assert.False(string.IsNullOrWhiteSpace(Json.String(body, "title")));
        return body;
    }

    /// <summary>API-3: a 400 shape error is a ValidationProblemDetails with <c>errors{}</c> and no <c>ruleId</c>.</summary>
    public static async Task<JsonElement> AssertValidationAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var body = await AssertAsync(response, HttpStatusCode.BadRequest, ct);
        Assert.False(Json.Has(body, "ruleId"), "A 400 shape error carries no ruleId (api-contract C2.6).");
        var errors = Json.Property(body, "errors");
        Assert.Equal(JsonValueKind.Object, errors.ValueKind);
        Assert.NotEmpty(errors.EnumerateObject());
        return errors;
    }

    /// <summary>True when some key of <c>errors{}</c> names the field (keys are JSON paths, e.g. <c>$.rememberMe</c>).</summary>
    public static bool NamesField(JsonElement errors, string field) =>
        errors.EnumerateObject().Any(error => error.Name.Contains(field, StringComparison.OrdinalIgnoreCase));
}
