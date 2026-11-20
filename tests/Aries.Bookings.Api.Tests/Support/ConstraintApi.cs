using System.Net;
using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Api-contract C8.5 / data-model C3's <c>AvailabilityWindow</c> on the wire: ISO days (1 = Mon … 7 = Sun) and local <c>HH:mm</c> times.</summary>
public sealed record WireWindow(int[] Days, string Opens, string Closes);

/// <summary>Data-model C3's <c>WhoMayBook</c> on the wire: allowed roles and/or a required flag.</summary>
public sealed record WireWhoMayBook(string[]? AllowedRoles, string? RequiredFlag);

/// <summary>
/// A <c>ConstraintSet</c> on the wire (api-contract C8.5: "one optional field per CON rule", data-model C3): CON-1
/// <c>maxDurationMinutes</c>, CON-2 <c>minNoticeMinutes</c>, CON-3 <c>horizonDays</c>, CON-4
/// <c>availabilityWindow</c>, CON-6 <c>whoMayBook</c>, CON-7 <c>bufferMinutes</c>, CON-8 <c>quota</c>, CON-9
/// <c>requiresApproval</c>. A null field is a kind this scope has no row for (a resource then falls back to its
/// type's default); a <c>PUT</c> replaces the scope's whole set, so a null removes that kind's row.
/// </summary>
public sealed record WireConstraintSet(
    int? MaxDurationMinutes = null,
    int? MinNoticeMinutes = null,
    int? HorizonDays = null,
    WireWindow? AvailabilityWindow = null,
    WireWhoMayBook? WhoMayBook = null,
    int? BufferMinutes = null,
    int? Quota = null,
    bool RequiresApproval = false)
{
    public static readonly string[] Fields =
    [
        "maxDurationMinutes", "minNoticeMinutes", "horizonDays", "availabilityWindow", "whoMayBook", "bufferMinutes", "quota",
        "requiresApproval",
    ];

    /// <summary>The request body, every field written (camelCase as the API's JSON options).</summary>
    public object Body() => new
    {
        maxDurationMinutes = MaxDurationMinutes,
        minNoticeMinutes = MinNoticeMinutes,
        horizonDays = HorizonDays,
        availabilityWindow = AvailabilityWindow is { } window ? new { days = window.Days, opens = window.Opens, closes = window.Closes } : null,
        whoMayBook = WhoMayBook is { } who ? new { allowedRoles = who.AllowedRoles, requiredFlag = who.RequiredFlag } : null,
        bufferMinutes = BufferMinutes,
        quota = Quota,
        requiresApproval = RequiresApproval,
    };
}

/// <summary>Testing C2's shared read-back helper for constraint sets and CON-10's rules.</summary>
public static class ConstraintApi
{
    public static string ResourcePath(Guid resourceId) => $"/api/resources/{resourceId}/constraints";

    public static string TypePath(string type) => $"/api/resource-types/{type}/constraints";

    public static string RulesPath(Guid resourceId) => $"/api/resources/{resourceId}/rules";

    public static string PreviewPath(Guid resourceId) => $"/api/resources/{resourceId}/constraint-previews";

    /// <summary>CON-10, the type defaults' words (api-contract C8.5; F5, David 2026-11-20).</summary>
    public static string TypeRulesPath(string type) => $"/api/resource-types/{type}/rules";

    /// <summary>CON-11, a proposed type default set (api-contract C8.5; F5, David 2026-11-20).</summary>
    public static string TypePreviewPath(string type) => $"/api/resource-types/{type}/constraint-previews";

    /// <summary>Mon–Fri 08:00–19:00, the rooms' default window.</summary>
    public static WireWindow OfficeHours() => new([1, 2, 3, 4, 5], "08:00", "19:00");

    private static int? Int(JsonElement element, string name)
    {
        var value = Json.Property(element, name);
        return value.ValueKind == JsonValueKind.Null ? null : value.GetInt32();
    }

    public static void AssertSet(JsonElement set, WireConstraintSet expected)
    {
        Assert.All(WireConstraintSet.Fields, field => Assert.True(Json.Has(set, field), $"A ConstraintSet carries '{field}': {set}."));
        Assert.Equal(expected.MaxDurationMinutes, Int(set, "maxDurationMinutes"));
        Assert.Equal(expected.MinNoticeMinutes, Int(set, "minNoticeMinutes"));
        Assert.Equal(expected.HorizonDays, Int(set, "horizonDays"));
        Assert.Equal(expected.BufferMinutes, Int(set, "bufferMinutes"));
        Assert.Equal(expected.Quota, Int(set, "quota"));
        Assert.Equal(expected.RequiresApproval, Json.Property(set, "requiresApproval").GetBoolean());

        var window = Json.Property(set, "availabilityWindow");
        if (expected.AvailabilityWindow is null)
        {
            Assert.Equal(JsonValueKind.Null, window.ValueKind);
        }
        else
        {
            Assert.Equal(expected.AvailabilityWindow.Days, Json.Array(window, "days").Select(day => day.GetInt32()));
            Assert.Equal(expected.AvailabilityWindow.Opens, Json.String(window, "opens"));
            Assert.Equal(expected.AvailabilityWindow.Closes, Json.String(window, "closes"));
        }

        var who = Json.Property(set, "whoMayBook");
        if (expected.WhoMayBook is null)
        {
            Assert.Equal(JsonValueKind.Null, who.ValueKind);
        }
        else
        {
            var roles = Json.Property(who, "allowedRoles");
            Assert.Equal(
                expected.WhoMayBook.AllowedRoles,
                roles.ValueKind == JsonValueKind.Null ? null : roles.EnumerateArray().Select(role => role.GetString()!).ToArray());
            Assert.Equal(expected.WhoMayBook.RequiredFlag, Json.String(who, "requiredFlag"));
        }
    }

    /// <summary>Reads the set back with <c>GET</c> (Admin) and compares every field (testing C2's full read-back).</summary>
    public static async Task AssertSetAsync(HttpClient admin, string path, WireConstraintSet expected, CancellationToken ct)
    {
        var response = await admin.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertSet(await Json.ReadAsync(response, ct), expected);
    }

    /// <summary>A use case's 404 (api-contract C2.4): one violation, so it names its rule; a route the API lacks does not.</summary>
    public static async Task AssertNotFoundAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 from a use case names its rule (api-contract C2).");
    }

    /// <summary>CON-10's <c>RuleText[]</c> as (ruleId, text) pairs, in order.</summary>
    public static IReadOnlyList<(string? RuleId, string? Text)> Rules(IEnumerable<JsonElement> rules) =>
        [.. rules.Select(rule => (Json.String(rule, "ruleId"), Json.String(rule, "text")))];

    /// <summary><c>GET /api/resources/{id}/rules</c> as (ruleId, text) pairs.</summary>
    public static Task<IReadOnlyList<(string? RuleId, string? Text)>> ReadRulesAsync(HttpClient client, Guid resourceId, CancellationToken ct) =>
        ReadRulesAtAsync(client, RulesPath(resourceId), ct);

    /// <summary><c>GET /api/resource-types/{type}/rules</c> as (ruleId, text) pairs.</summary>
    public static Task<IReadOnlyList<(string? RuleId, string? Text)>> ReadTypeRulesAsync(HttpClient client, string type, CancellationToken ct) =>
        ReadRulesAtAsync(client, TypeRulesPath(type), ct);

    private static async Task<IReadOnlyList<(string? RuleId, string? Text)>> ReadRulesAtAsync(HttpClient client, string path, CancellationToken ct)
    {
        var response = await client.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        return Rules(body.EnumerateArray());
    }
}
