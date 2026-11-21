using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// AUDIT-1 entries for F5's writes, whose entity id the API does not return: by what they did (the actions on one
/// resource, or one action anywhere), and a constraint entry by its entity id, the <c>constraints.id</c> of the
/// (scope, kind) row it changed (data-model C8, F5/6). <c>resource_type_code</c> is read by raw SQL, after an assertion
/// that the column exists, so a missing migration fails on an assertion, not an SQL error.
/// </summary>
public static class ActivityRows
{
    /// <summary>The highest <c>audit_entries.id</c> so far (0 when there is none): the entries a write adds come after it.</summary>
    public static async Task<long> LastIdAsync(ApiFactory factory, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT coalesce(max(id), 0) FROM audit_entries", connection);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    /// <summary>The <c>constraint.set</c> and <c>constraint.removed</c> entries written after entry <paramref name="afterId"/>, oldest first.</summary>
    public static async Task<IReadOnlyList<AuditRow>> ConstraintEntriesAfterAsync(ApiFactory factory, long afterId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            $"SELECT {AuditRows.Columns} FROM audit_entries WHERE action IN ('constraint.set', 'constraint.removed') AND id > @after ORDER BY id",
            connection);
        command.Parameters.AddWithValue("after", afterId);
        return await AuditRows.ReadAsync(command, ct);
    }

    /// <summary>
    /// The Constraint entries whose <c>entity_id</c> is <paramref name="constraintId"/>, a <c>constraints.id</c>
    /// (data-model C8: one entry per changed kind, keyed by that kind's row), oldest first.
    /// </summary>
    public static async Task<IReadOnlyList<AuditRow>> ForConstraintRowAsync(ApiFactory factory, Guid constraintId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            $"SELECT {AuditRows.Columns} FROM audit_entries WHERE entity_type = 'Constraint' AND entity_id = @id ORDER BY id", connection);
        command.Parameters.AddWithValue("id", constraintId);
        return await AuditRows.ReadAsync(command, ct);
    }

    /// <summary>
    /// Entry <paramref name="entryId"/>'s <c>resource_type_code</c> (data-model C8: the type on a type-default
    /// Constraint entry, null otherwise). Asserts first that the column exists.
    /// </summary>
    public static async Task<string?> ResourceTypeCodeAsync(ApiFactory factory, long entryId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using (var exists = new NpgsqlCommand(
            """
            SELECT EXISTS (SELECT 1 FROM information_schema.columns
                           WHERE table_schema = 'public' AND table_name = 'audit_entries' AND column_name = 'resource_type_code')
            """,
            connection))
        {
            Assert.True(
                (bool)(await exists.ExecuteScalarAsync(ct))!,
                "audit_entries has no resource_type_code column: a type-default Constraint entry has nowhere to name its type (data-model C8, F5/6).");
        }

        await using var command = new NpgsqlCommand("SELECT resource_type_code FROM audit_entries WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", entryId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        Assert.True(await reader.ReadAsync(ct), $"No audit entry {entryId}.");
        return reader.IsDBNull(0) ? null : reader.GetString(0);
    }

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
