using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// One <c>audit_entries</c> row to insert as data-model C8 defines it (the id is the table's identity). <c>Changes</c>
/// are (field, before, after) triples, written as the <c>jsonb</c> object <c>{"field": {"before", "after"}}</c>.
/// </summary>
public sealed record AuditEntryRow(
    DateTimeOffset OccurredAt,
    Guid? ActorUserId,
    Guid? OnBehalfOfUserId,
    string Channel,
    string Action,
    string EntityType,
    Guid EntityId,
    Guid? ResourceId,
    IReadOnlyList<(string Field, string? Before, string? After)> Changes,
    string? Reason);

/// <summary>
/// AUDIT-2's history written straight by SQL, so a read test owns its rows and their instants (the table is
/// append-only: inserts are allowed, updates and deletes are not). Asserts the table exists first.
/// </summary>
public static class AuditEntryRows
{
    /// <summary>Inserts the row and returns its <c>audit_entries.id</c>.</summary>
    public static async Task<long> InsertAsync(ApiFactory factory, AuditEntryRow row, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        var changes = System.Text.Json.JsonSerializer.Serialize(
            row.Changes.ToDictionary(change => change.Field, change => new { before = change.Before, after = change.After }));
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO audit_entries (occurred_at, actor_user_id, on_behalf_of_user_id, channel, action, entity_type, entity_id,
                                       resource_id, changes, reason)
            VALUES (@at, @actor, @onBehalfOf, @channel, @action, @entityType, @entityId, @resource, CAST(@changes AS jsonb), @reason)
            RETURNING id
            """,
            connection);
        command.Parameters.AddWithValue("at", row.OccurredAt);
        command.Parameters.Add(new NpgsqlParameter<Guid?>("actor", row.ActorUserId));
        command.Parameters.Add(new NpgsqlParameter<Guid?>("onBehalfOf", row.OnBehalfOfUserId));
        command.Parameters.AddWithValue("channel", row.Channel);
        command.Parameters.AddWithValue("action", row.Action);
        command.Parameters.AddWithValue("entityType", row.EntityType);
        command.Parameters.AddWithValue("entityId", row.EntityId);
        command.Parameters.Add(new NpgsqlParameter<Guid?>("resource", row.ResourceId));
        command.Parameters.AddWithValue("changes", changes);
        command.Parameters.Add(new NpgsqlParameter<string?>("reason", row.Reason));
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }
}
