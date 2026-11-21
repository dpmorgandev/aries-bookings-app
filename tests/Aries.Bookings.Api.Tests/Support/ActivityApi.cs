using System.Net;
using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>A change on the wire: <c>{field, before, after}</c>.</summary>
public sealed record WireChange(string? Field, string? Before, string? After);

/// <summary>
/// Api-contract C8.8's <c>ActivityEntry</c> on the wire: <c>{id, at, actor: {id, name}, onBehalfOf: {id, name} | null,
/// action, entityType, entityId, entityLabel, changes: [{field, before, after}], reason, channel, assistantPrompt}</c>.
/// <see cref="Fields"/> is every property the entry carries.
/// </summary>
public sealed record WireActivityEntry(
    long Id,
    string? At,
    Guid? ActorId,
    string? ActorName,
    Guid? OnBehalfOfId,
    string? OnBehalfOfName,
    string? Action,
    string? EntityType,
    Guid EntityId,
    string? EntityLabel,
    IReadOnlyList<WireChange> Changes,
    string? Reason,
    string? Channel,
    string? AssistantPrompt,
    IReadOnlyList<string> Fields)
{
    public static WireActivityEntry From(JsonElement entry)
    {
        var actor = Json.Property(entry, "actor");
        var onBehalfOf = Json.Property(entry, "onBehalfOf");
        return new WireActivityEntry(
            Json.Property(entry, "id").GetInt64(),
            Json.String(entry, "at"),
            actor.ValueKind == JsonValueKind.Null ? null : Json.Property(actor, "id").GetGuid(),
            actor.ValueKind == JsonValueKind.Null ? null : Json.String(actor, "name"),
            onBehalfOf.ValueKind == JsonValueKind.Null ? null : Json.Property(onBehalfOf, "id").GetGuid(),
            onBehalfOf.ValueKind == JsonValueKind.Null ? null : Json.String(onBehalfOf, "name"),
            Json.String(entry, "action"),
            Json.String(entry, "entityType"),
            Json.Property(entry, "entityId").GetGuid(),
            Json.String(entry, "entityLabel"),
            [.. Json.Array(entry, "changes").Select(change => new WireChange(
                Json.String(change, "field"), Json.String(change, "before"), Json.String(change, "after")))],
            Json.String(entry, "reason"),
            Json.String(entry, "channel"),
            Json.String(entry, "assistantPrompt"),
            [.. entry.EnumerateObject().Select(property => property.Name)]);
    }
}

/// <summary>One <c>Page&lt;ActivityEntry&gt;</c> (api-contract C9): <c>{items, page, pageSize, totalCount}</c>.</summary>
public sealed record WireActivityPage(IReadOnlyList<WireActivityEntry> Items, int Page, int PageSize, int TotalCount);

/// <summary>Testing C2's shared read helper for <c>GET /api/activity-entries</c> (AUDIT-2).</summary>
public static class ActivityApi
{
    public const string Path = "/api/activity-entries";

    public static readonly string[] EntryFields =
    [
        "action", "actor", "assistantPrompt", "at", "changes", "channel", "entityId", "entityLabel", "entityType", "id", "onBehalfOf",
        "reason",
    ];

    /// <summary><c>GET {path}</c>: 200 and a page of entries.</summary>
    public static async Task<WireActivityPage> ReadAsync(HttpClient client, string path, CancellationToken ct)
    {
        var response = await client.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        return new WireActivityPage(
            [.. Json.Array(body, "items").Select(WireActivityEntry.From)],
            Json.Property(body, "page").GetInt32(),
            Json.Property(body, "pageSize").GetInt32(),
            Json.Property(body, "totalCount").GetInt32());
    }
}
