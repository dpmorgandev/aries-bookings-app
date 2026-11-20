using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// AUDIT-1 entries found by what they did rather than by entity id, for F5's writes whose entity id the API does not
/// return (a constraint row, a catering order): the actions on one resource, or one action anywhere.
/// </summary>
public static class ActivityRows
{
    /// <summary>The actions recorded against <paramref name="resourceId"/> (<c>audit_entries.resource_id</c>), oldest first.</summary>
    public static async Task<IReadOnlyList<string>> ActionsForResourceAsync(ApiFactory factory, Guid resourceId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT action FROM audit_entries WHERE resource_id = @id ORDER BY id", connection);
        command.Parameters.AddWithValue("id", resourceId);
        return await ReadStringsAsync(command, ct);
    }

    /// <summary>How many entries carry this action (for type-wide writes with no resource).</summary>
    public static async Task<long> CountActionAsync(ApiFactory factory, string action, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM audit_entries WHERE action = @action", connection);
        command.Parameters.AddWithValue("action", action);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    /// <summary>The (actor, on behalf of, entity type) of entries with this action on the resource.</summary>
    public static async Task<IReadOnlyList<(Guid? Actor, Guid? OnBehalfOf, string EntityType)>> WhoForResourceAsync(
        ApiFactory factory, Guid resourceId, string action, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT actor_user_id, on_behalf_of_user_id, entity_type FROM audit_entries WHERE resource_id = @id AND action = @action ORDER BY id",
            connection);
        command.Parameters.AddWithValue("id", resourceId);
        command.Parameters.AddWithValue("action", action);
        var rows = new List<(Guid?, Guid?, string)>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add((reader.IsDBNull(0) ? null : reader.GetGuid(0), reader.IsDBNull(1) ? null : reader.GetGuid(1), reader.GetString(2)));
        }

        return rows;
    }

    /// <summary>
    /// Each entry on <paramref name="resourceId"/>, oldest first: its action and the fields its <c>changes</c> name
    /// (sorted ordinally), so a test can tell which constraint kinds an entry recorded (data-model C8).
    /// </summary>
    public static async Task<IReadOnlyList<(string Action, IReadOnlyList<string> Fields)>> ChangesForResourceAsync(
        ApiFactory factory, Guid resourceId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT action, changes::text FROM audit_entries WHERE resource_id = @id ORDER BY id", connection);
        command.Parameters.AddWithValue("id", resourceId);
        var rows = new List<(string, IReadOnlyList<string>)>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            using var changes = System.Text.Json.JsonDocument.Parse(reader.GetString(1));
            IReadOnlyList<string> fields = changes.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object
                ? [.. changes.RootElement.EnumerateObject().Select(field => field.Name).Order(StringComparer.Ordinal)]
                : [];
            rows.Add((reader.GetString(0), fields));
        }

        return rows;
    }

    private static async Task<IReadOnlyList<string>> ReadStringsAsync(NpgsqlCommand command, CancellationToken ct)
    {
        var values = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            values.Add(reader.GetString(0));
        }

        return values;
    }
}
