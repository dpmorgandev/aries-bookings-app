using System.Text.Json;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>One <c>audit_entries</c> row as data-model C8 defines it; <c>Changes</c> is the <c>jsonb</c> column.</summary>
public sealed record AuditRow(
    long Id,
    DateTimeOffset OccurredAt,
    Guid? ActorUserId,
    Guid? OnBehalfOfUserId,
    string Channel,
    string Action,
    string EntityType,
    Guid EntityId,
    Guid? ResourceId,
    JsonElement Changes,
    string? Reason)
{
    /// <summary><c>changes</c> is <c>{"&lt;field&gt;": {"before": …, "after": …}}</c>; the value as text, or null.</summary>
    public string? Before(string field) => Value(field, "before");

    public string? After(string field) => Value(field, "after");

    public bool Records(string field) => Changes.ValueKind == JsonValueKind.Object && Changes.TryGetProperty(field, out _);

    private string? Value(string field, string side)
    {
        Assert.True(Records(field), $"The entry's changes have no '{field}': {Changes}.");
        var value = Changes.GetProperty(field).GetProperty(side);
        return value.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => value.GetString(),
            _ => value.GetRawText(),
        };
    }
}

/// <summary>AUDIT-1 reads straight from the database, so the tests check what was committed, not what the API says.</summary>
public static class AuditRows
{
    /// <summary>The columns <see cref="ReadAsync"/> reads, in <see cref="AuditRow"/>'s order.</summary>
    public const string Columns =
        "id, occurred_at, actor_user_id, on_behalf_of_user_id, channel, action, entity_type, entity_id, resource_id, changes::text, reason";

    public static async Task<IReadOnlyList<AuditRow>> ForEntityAsync(ApiFactory factory, Guid entityId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand($"SELECT {Columns} FROM audit_entries WHERE entity_id = @id ORDER BY id", connection);
        command.Parameters.AddWithValue("id", entityId);
        return await ReadAsync(command, ct);
    }

    /// <summary>The entries on the resource with this action (e.g. <c>booking.created</c>), oldest first.</summary>
    public static async Task<IReadOnlyList<AuditRow>> OnResourceAsync(ApiFactory factory, Guid resourceId, string action, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            $"SELECT {Columns} FROM audit_entries WHERE resource_id = @resource AND action = @action ORDER BY id", connection);
        command.Parameters.AddWithValue("resource", resourceId);
        command.Parameters.AddWithValue("action", action);
        return await ReadAsync(command, ct);
    }

    /// <summary>Reads every row of a <c>SELECT {<see cref="Columns"/>} FROM audit_entries …</c> command as <see cref="AuditRow"/>s.</summary>
    public static async Task<IReadOnlyList<AuditRow>> ReadAsync(NpgsqlCommand command, CancellationToken ct)
    {
        var rows = new List<AuditRow>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            using var changes = JsonDocument.Parse(reader.GetString(9));
            rows.Add(new AuditRow(
                reader.GetInt64(0),
                reader.GetFieldValue<DateTimeOffset>(1),
                reader.IsDBNull(2) ? null : reader.GetGuid(2),
                reader.IsDBNull(3) ? null : reader.GetGuid(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetString(6),
                reader.GetGuid(7),
                reader.IsDBNull(8) ? null : reader.GetGuid(8),
                changes.RootElement.Clone(),
                reader.IsDBNull(10) ? null : reader.GetString(10)));
        }

        return rows;
    }

    /// <summary>Every entry in the class's database: a refused write must leave this unchanged.</summary>
    public static async Task<long> CountAsync(ApiFactory factory, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM audit_entries", connection);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    /// <summary>The one entry for the entity with this action, its who, when and channel checked (AUDIT-1).</summary>
    public static async Task<AuditRow> AssertSingleAsync(
        ApiFactory factory, Guid entityId, string action, string entityType, Guid actorId, string channel, CancellationToken ct)
    {
        var rows = await ForEntityAsync(factory, entityId, ct);
        var row = Assert.Single(rows, candidate => candidate.Action == action);
        Assert.Equal(entityType, row.EntityType);
        Assert.Equal(actorId, row.ActorUserId);
        Assert.Null(row.OnBehalfOfUserId);
        Assert.Equal(factory.Clock.GetUtcNow(), row.OccurredAt);
        Assert.Equal(channel, row.Channel);
        return row;
    }
}
