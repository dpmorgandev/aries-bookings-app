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

    /// <summary>
    /// The 500 api-contract C2.7 gives any unexpected failure: generic, a traceId, no ruleId, nothing of the exception
    /// (no Npgsql name, no <c>57P01</c> from a terminated backend).
    /// </summary>
    public static async Task<JsonElement> AssertGenericServerErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var problem = await AssertAsync(response, HttpStatusCode.InternalServerError, ct);
        Assert.False(Json.Has(problem, "ruleId"), $"An unexpected failure carries no ruleId (api-contract C2.7): {problem}.");
        Assert.DoesNotContain("Npgsql", problem.GetRawText(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("57P01", problem.GetRawText(), StringComparison.Ordinal);
        return problem;
    }

    /// <summary>Api-contract C2.8: the problem's <c>title</c> and <c>detail</c>, each exactly.</summary>
    public static void AssertWords(JsonElement problem, string title, string detail)
    {
        Assert.Equal(title, Json.String(problem, "title"));
        Assert.Equal(detail, Json.String(problem, "detail"));
    }

    /// <summary>
    /// A 422 with exactly one violation (api-contract C2.4, C2.8): <c>title</c>, top-level <c>detail</c>, and
    /// <c>violations[]</c> holding that one rule and that one detail, each compared exactly.
    /// </summary>
    public static void AssertSingleViolation(JsonElement problem, string ruleId, string title, string detail)
    {
        AssertWords(problem, title, detail);
        Assert.Equal([ruleId], ViolationRuleIds(problem));
        Assert.Equal([detail], ViolationDetails(problem));
    }

    /// <summary>A 422's <c>violations[]</c> rule IDs, in order (api-contract C2.4).</summary>
    public static IReadOnlyList<string?> ViolationRuleIds(JsonElement problem) =>
        [.. Json.Array(problem, "violations").Select(violation => Json.String(violation, "ruleId"))];

    /// <summary>A 422's <c>violations[]</c> details, in order (api-contract C2.4, C2.8).</summary>
    public static IReadOnlyList<string?> ViolationDetails(JsonElement problem) =>
        [.. Json.Array(problem, "violations").Select(violation => Json.String(violation, "detail"))];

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

    /// <summary>
    /// True when <c>errors{}</c> has exactly this key, compared ordinally and case-sensitively (api-contract C2.6):
    /// a body field is its JSON path (<c>$.reason</c>), a query or header error its wire name (<c>pageSize</c>,
    /// <c>Idempotency-Key</c>). <c>Reason</c> does not name <c>$.reason</c> (F3/13).
    /// </summary>
    public static bool NamesField(JsonElement errors, string key) =>
        errors.EnumerateObject().Any(error => string.Equals(error.Name, key, StringComparison.Ordinal));

    /// <summary><c>errors{}</c>'s keys, sorted ordinally.</summary>
    public static IReadOnlyList<string> Keys(JsonElement errors) =>
        [.. errors.EnumerateObject().Select(error => error.Name).Order(StringComparer.Ordinal)];

    /// <summary>
    /// The complete set of <c>errors{}</c> keys, each exact and case-sensitive (api-contract C2.6; F3/13): no stray
    /// key such as <c>request</c> beside the formatter's <c>$.&lt;field&gt;</c>, no C# member name such as <c>Reason</c>.
    /// </summary>
    public static void AssertKeys(JsonElement errors, params string[] keys) =>
        Assert.Equal(keys.Order(StringComparer.Ordinal), Keys(errors));

    /// <summary>
    /// Every <c>errors{}</c> key starts with <paramref name="prefix"/> (ordinal, case-sensitive), for a body error whose
    /// exact path includes an index the contract does not pin (e.g. <c>$.features[0]</c>; F3/13).
    /// </summary>
    public static void AssertEveryKeyStartsWith(JsonElement errors, string prefix)
    {
        var keys = Keys(errors);
        Assert.NotEmpty(keys);
        Assert.All(keys, key => Assert.StartsWith(prefix, key, StringComparison.Ordinal));
    }
}
