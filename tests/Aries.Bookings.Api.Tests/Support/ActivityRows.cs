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
