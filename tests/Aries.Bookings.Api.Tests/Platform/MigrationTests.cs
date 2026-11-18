using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// DATA-1 (architecture C11, data-model C4, C6, C11, C12): starting the app applies the real EF migrations to an
/// empty Postgres database; the F2 migration creates btree_gist and the first tables as data-model defines them.
/// </summary>
public sealed class MigrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<T> ScalarAsync<T>(string sql, CancellationToken ct)
    {
        _ = factory.Services; // start the app: migrations run before it listens
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(sql, connection);
        return (T)(await command.ExecuteScalarAsync(ct))!;
    }

    private async Task<Dictionary<string, (string Type, bool Nullable)>> ColumnsAsync(string table, CancellationToken ct)
    {
        _ = factory.Services;
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT column_name, data_type, is_nullable FROM information_schema.columns WHERE table_schema = 'public' AND table_name = @table",
            connection);
        command.Parameters.AddWithValue("table", table);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var columns = new Dictionary<string, (string, bool)>(StringComparer.Ordinal);
        while (await reader.ReadAsync(ct))
        {
            columns[reader.GetString(0)] = (reader.GetString(1), reader.GetString(2) == "YES");
        }

        return columns;
    }

    private static void AssertColumn(Dictionary<string, (string Type, bool Nullable)> columns, string name, string type, bool nullable)
    {
        Assert.True(columns.ContainsKey(name), $"Missing column {name}; found: {string.Join(", ", columns.Keys)}.");
        Assert.Equal((type, nullable), columns[name]);
    }

    private async Task<bool> UniqueIndexExistsAsync(string table, string index, CancellationToken ct) =>
        await ScalarAsync<bool>(
            $"SELECT EXISTS (SELECT 1 FROM pg_indexes WHERE schemaname = 'public' AND tablename = '{table}' AND indexname = '{index}' AND indexdef LIKE 'CREATE UNIQUE INDEX%')",
            ct);

    [Fact]
    [Trait("Rule", "DATA-1")]
    public async Task App_start_applies_the_migrations_and_records_them()
    {
        var ct = TestContext.Current.CancellationToken;

        var historyExists = await ScalarAsync<bool>("SELECT to_regclass('public.\"__EFMigrationsHistory\"') IS NOT NULL", ct);

        Assert.True(historyExists, "No __EFMigrationsHistory table: the app did not run MigrateAsync at start (DATA-1).");
        var applied = await ScalarAsync<long>("SELECT count(*) FROM \"__EFMigrationsHistory\"", ct);
        Assert.True(applied >= 1, "No migration was recorded as applied.");
    }

    [Fact]
    [Trait("Rule", "DATA-1")]
    public async Task First_migration_installs_btree_gist()
    {
        var ct = TestContext.Current.CancellationToken;

        var installed = await ScalarAsync<long>("SELECT count(*) FROM pg_extension WHERE extname = 'btree_gist'", ct);

        Assert.Equal(1, installed);
    }

    [Fact]
    [Trait("Rule", "DATA-1")]
    public async Task Users_table_has_the_data_model_columns()
    {
        var ct = TestContext.Current.CancellationToken;

        var columns = await ColumnsAsync("users", ct);

        AssertColumn(columns, "id", "uuid", false);
        AssertColumn(columns, "name", "text", false);
        AssertColumn(columns, "email", "text", false);
        AssertColumn(columns, "password_hash", "text", false);
        AssertColumn(columns, "role", "text", false);
        AssertColumn(columns, "flags", "ARRAY", false);
        AssertColumn(columns, "is_active", "boolean", false);
        AssertColumn(columns, "created_at", "timestamp with time zone", false);
        Assert.True(await UniqueIndexExistsAsync("users", "ux_users_email", ct), "Missing unique index ux_users_email.");
    }

    [Fact]
    [Trait("Rule", "DATA-1")]
    public async Task Resources_table_has_the_data_model_columns()
    {
        var ct = TestContext.Current.CancellationToken;

        var columns = await ColumnsAsync("resources", ct);

        AssertColumn(columns, "id", "uuid", false);
        AssertColumn(columns, "type_code", "text", false);
        AssertColumn(columns, "name", "text", false);
        AssertColumn(columns, "name_key", "text", false);
        AssertColumn(columns, "location", "text", false);
        AssertColumn(columns, "description", "text", false);
        AssertColumn(columns, "seats", "integer", true);
        AssertColumn(columns, "features", "ARRAY", false);
        AssertColumn(columns, "plate", "text", true);
        AssertColumn(columns, "is_retired", "boolean", false);
        AssertColumn(columns, "retired_at", "timestamp with time zone", true);
        AssertColumn(columns, "created_at", "timestamp with time zone", false);
        Assert.True(
            await UniqueIndexExistsAsync("resources", "ux_resources_type_name", ct),
            "Missing unique index ux_resources_type_name.");
    }

    [Fact]
    [Trait("Rule", "DATA-1")]
    public async Task Migration_inserts_the_room_car_and_catering_resource_types()
    {
        var ct = TestContext.Current.CancellationToken;
        await factory.AssertTableExistsAsync("resource_types", ct);

        var rows = await ScalarAsync<string>(
            "SELECT string_agg(code || ':' || is_time_exclusive, ',' ORDER BY code) FROM resource_types", ct);

        Assert.Equal("Car:true,Catering:false,Room:true", rows);
    }

    [Fact]
    [Trait("Rule", "DATA-1")]
    public async Task Idempotency_keys_table_has_its_user_and_key_primary_key()
    {
        var ct = TestContext.Current.CancellationToken;

        var columns = await ColumnsAsync("idempotency_keys", ct);

        AssertColumn(columns, "user_id", "uuid", false);
        AssertColumn(columns, "key", "text", false);
        AssertColumn(columns, "request_hash", "text", false);
        AssertColumn(columns, "status_code", "integer", true);
        AssertColumn(columns, "response_body", "text", true);
        AssertColumn(columns, "expires_at", "timestamp with time zone", false);
        var primaryKey = await ScalarAsync<string>(
            """
            SELECT string_agg(a.attname, ',' ORDER BY array_position(i.indkey, a.attnum))
            FROM pg_index i JOIN pg_attribute a ON a.attrelid = i.indrelid AND a.attnum = ANY(i.indkey)
            WHERE i.indrelid = 'public.idempotency_keys'::regclass AND i.indisprimary
            """,
            ct);
        Assert.Equal("user_id,key", primaryKey);
    }
}
