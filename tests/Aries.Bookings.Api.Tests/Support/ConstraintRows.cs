using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// The <c>constraints</c> table straight from SQL (data-model C3, C6): one row per (scope, kind), the scope a resource
/// or a type. Tests write their rows here so a booking test does not depend on the constraint routes. Each entry
/// point first asserts the table exists, so a missing migration fails on an assertion, not an SQL error.
/// </summary>
public static class ConstraintRows
{
    private static readonly IReadOnlyDictionary<(string Type, string Kind), Guid> TypeRowIds = new Dictionary<(string, string), Guid>
    {
        [("Room", "MaxDuration")] = new("0193b2c5-0000-7000-8000-000000000001"),
        [("Room", "Horizon")] = new("0193b2c5-0000-7000-8000-000000000002"),
        [("Room", "AvailabilityWindow")] = new("0193b2c5-0000-7000-8000-000000000003"),
        [("Car", "MaxDuration")] = new("0193b2c5-0000-7000-8000-000000000004"),
        [("Car", "Horizon")] = new("0193b2c5-0000-7000-8000-000000000005"),
        [("Car", "WhoMayBook")] = new("0193b2c5-0000-7000-8000-000000000006"),
        [("Car", "Buffer")] = new("0193b2c5-0000-7000-8000-000000000007"),
        [("Car", "Quota")] = new("0193b2c5-0000-7000-8000-000000000008"),
        [("Catering", "MinNotice")] = new("0193b2c5-0000-7000-8000-000000000009"),
    };

    private static int sequence;

    /// <summary>One row's value columns; only those its kind needs are set (data-model C6's per-kind check).</summary>
    public sealed record Values(
        int? Minutes = null,
        int? Days = null,
        int? Count = null,
        int[]? WindowDays = null,
        TimeOnly? Opens = null,
        TimeOnly? Closes = null,
        string[]? AllowedRoles = null,
        string? RequiredFlag = null);

    /// <summary>Data-model C10's type defaults (rooms 4 h, 60 days, Mon–Fri 08:00–19:00; cars 3 days, 60 days, drivers, 30 min, 2; catering 24 h), once per database.</summary>
    public static async Task InsertSeedTypeDefaultsAsync(ApiFactory factory, CancellationToken ct)
    {
        await InsertTypeAsync(factory, "Room", "MaxDuration", new Values(Minutes: 240), ct);
        await InsertTypeAsync(factory, "Room", "Horizon", new Values(Days: 60), ct);
        await InsertTypeAsync(factory, "Room", "AvailabilityWindow", Weekdays(8, 19), ct);
        await InsertTypeAsync(factory, "Car", "MaxDuration", new Values(Minutes: 4320), ct);
        await InsertTypeAsync(factory, "Car", "Horizon", new Values(Days: 60), ct);
        await InsertTypeAsync(factory, "Car", "WhoMayBook", new Values(RequiredFlag: "driver"), ct);
        await InsertTypeAsync(factory, "Car", "Buffer", new Values(Minutes: 30), ct);
        await InsertTypeAsync(factory, "Car", "Quota", new Values(Count: 2), ct);
        await InsertTypeAsync(factory, "Catering", "MinNotice", new Values(Minutes: 1440), ct);
    }

    /// <summary>Mon–Fri from <paramref name="opens"/> to <paramref name="closes"/> (ISO days 1–5, data-model C3).</summary>
    public static Values Weekdays(int opens, int closes) =>
        new(WindowDays: [1, 2, 3, 4, 5], Opens: new TimeOnly(opens, 0), Closes: new TimeOnly(closes, 0));

    /// <summary>A type default row (<c>resource_id</c> null); a second insert of the same (type, kind) is ignored.</summary>
    public static async Task InsertTypeAsync(ApiFactory factory, string typeCode, string kind, Values values, CancellationToken ct)
    {
        var id = TypeRowIds.TryGetValue((typeCode, kind), out var known)
            ? known
            : new Guid($"0193b2c5-0000-7000-8000-1{Interlocked.Increment(ref sequence):x11}");
        await InsertAsync(factory, id, typeCode, null, kind, values, ct);
    }

    /// <summary>A resource's own row (<c>resource_type_code</c> null), over its type's default (data-model C3).</summary>
    public static Task InsertResourceAsync(ApiFactory factory, Guid resourceId, string kind, Values values, CancellationToken ct) =>
        InsertAsync(factory, new Guid($"0193b2c5-0000-7000-8000-2{Interlocked.Increment(ref sequence):x11}"), null, resourceId, kind, values, ct);

    /// <summary>The kinds of the resource's own rows, sorted.</summary>
    public static async Task<IReadOnlyList<string>> KindsForResourceAsync(ApiFactory factory, Guid resourceId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT kind FROM constraints WHERE resource_id = @id ORDER BY kind", connection);
        command.Parameters.AddWithValue("id", resourceId);
        var kinds = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            kinds.Add(reader.GetString(0));
        }

        return kinds;
    }

    /// <summary>A resource's own <c>minutes</c> for one kind, or null when it has no such row.</summary>
    public static async Task<int?> MinutesForResourceAsync(ApiFactory factory, Guid resourceId, string kind, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT minutes FROM constraints WHERE resource_id = @id AND kind = @kind", connection);
        command.Parameters.AddWithValue("id", resourceId);
        command.Parameters.AddWithValue("kind", kind);
        return await command.ExecuteScalarAsync(ct) is int minutes ? minutes : null;
    }

    /// <summary>A type default's <c>minutes</c> for one kind (<c>resource_id</c> null), or null when the type has no such row.</summary>
    public static async Task<int?> MinutesForTypeAsync(ApiFactory factory, string typeCode, string kind, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT minutes FROM constraints WHERE resource_type_code = @type AND resource_id IS NULL AND kind = @kind", connection);
        command.Parameters.AddWithValue("type", typeCode);
        command.Parameters.AddWithValue("kind", kind);
        return await command.ExecuteScalarAsync(ct) is int minutes ? minutes : null;
    }

    /// <summary>The <c>constraints.id</c> of a type default's row for one kind (<c>resource_id</c> null), or null when the type has none.</summary>
    public static async Task<Guid?> IdForTypeAsync(ApiFactory factory, string typeCode, string kind, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT id FROM constraints WHERE resource_type_code = @type AND resource_id IS NULL AND kind = @kind", connection);
        command.Parameters.AddWithValue("type", typeCode);
        command.Parameters.AddWithValue("kind", kind);
        return await command.ExecuteScalarAsync(ct) is Guid id ? id : null;
    }

    /// <summary>The <c>constraints.id</c> of a resource's own row for one kind, or null when it has none.</summary>
    public static async Task<Guid?> IdForResourceAsync(ApiFactory factory, Guid resourceId, string kind, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT id FROM constraints WHERE resource_id = @id AND kind = @kind", connection);
        command.Parameters.AddWithValue("id", resourceId);
        command.Parameters.AddWithValue("kind", kind);
        return await command.ExecuteScalarAsync(ct) is Guid id ? id : null;
    }

    /// <summary>Row <paramref name="id"/>'s <c>updated_at</c>, or null when there is no such row.</summary>
    public static async Task<DateTimeOffset?> UpdatedAtAsync(ApiFactory factory, Guid id, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT updated_at FROM constraints WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? reader.GetFieldValue<DateTimeOffset>(0) : null;
    }

    /// <summary>A <c>WhoMayBook</c> row's value columns exactly as stored (CON-6, data-model C3).</summary>
    public sealed record WhoMayBookColumns(string[]? AllowedRoles, string? RequiredFlag);

    /// <summary>The resource's own <c>WhoMayBook</c> row's <c>allowed_roles</c> and <c>required_flag</c>, or null when it has none.</summary>
    public static async Task<WhoMayBookColumns?> WhoMayBookForResourceAsync(ApiFactory factory, Guid resourceId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT allowed_roles, required_flag FROM constraints WHERE resource_id = @id AND kind = 'WhoMayBook'", connection);
        command.Parameters.AddWithValue("id", resourceId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
        {
            return null;
        }

        return new WhoMayBookColumns(
            reader.IsDBNull(0) ? null : reader.GetFieldValue<string[]>(0),
            reader.IsDBNull(1) ? null : reader.GetString(1));
    }

    private static async Task InsertAsync(
        ApiFactory factory, Guid id, string? typeCode, Guid? resourceId, string kind, Values values, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("constraints", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO constraints (id, resource_type_code, resource_id, kind, minutes, days, count, window_days,
                                     window_opens, window_closes, allowed_roles, required_flag, updated_at)
            VALUES (@id, @type, @resource, @kind, @minutes, @days, @count, @windowDays,
                    @opens, @closes, @roles, @flag, @updated)
            ON CONFLICT DO NOTHING
            """,
            connection);
        command.Parameters.AddWithValue("id", id);
        command.Parameters.Add(new NpgsqlParameter<string?>("type", typeCode));
        command.Parameters.Add(new NpgsqlParameter<Guid?>("resource", resourceId));
        command.Parameters.AddWithValue("kind", kind);
        command.Parameters.Add(new NpgsqlParameter<int?>("minutes", values.Minutes));
        command.Parameters.Add(new NpgsqlParameter<int?>("days", values.Days));
        command.Parameters.Add(new NpgsqlParameter<int?>("count", values.Count));
        command.Parameters.Add(new NpgsqlParameter<int[]?>("windowDays", values.WindowDays));
        command.Parameters.Add(new NpgsqlParameter<TimeOnly?>("opens", values.Opens));
        command.Parameters.Add(new NpgsqlParameter<TimeOnly?>("closes", values.Closes));
        command.Parameters.Add(new NpgsqlParameter<string[]?>("roles", values.AllowedRoles));
        command.Parameters.Add(new NpgsqlParameter<string?>("flag", values.RequiredFlag));
        command.Parameters.AddWithValue("updated", TestClock.Now);
        await command.ExecuteNonQueryAsync(ct);
    }
}
