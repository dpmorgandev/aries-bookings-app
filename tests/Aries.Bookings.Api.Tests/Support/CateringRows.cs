using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>One <c>catering_orders</c> row (data-model C6), as committed.</summary>
public sealed record CateringOrderRow(Guid Id, Guid CateringItemId, int Headcount, string? Notes, string Status, DateTimeOffset? CancelledAt);

/// <summary>
/// RES-4's tables straight from SQL (data-model C6): menu items a test brings, and the orders a booking committed.
/// Each entry point first asserts the table exists, so a missing migration fails on an assertion, not an SQL error.
/// </summary>
public static class CateringRows
{
    public static async Task InsertItemAsync(ApiFactory factory, Guid id, string name, string description, bool retired, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("catering_items", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "INSERT INTO catering_items (id, name, name_key, description, is_retired) VALUES (@id, @name, @key, @description, @retired)",
            connection);
        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("key", name.Trim().ToLowerInvariant());
        command.Parameters.AddWithValue("description", description);
        command.Parameters.AddWithValue("retired", retired);
        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>An active order on <paramref name="bookingId"/> (data-model C6), for a booking the test inserted by SQL.</summary>
    public static async Task InsertActiveOrderAsync(
        ApiFactory factory, Guid id, Guid bookingId, Guid itemId, int headcount, DateTimeOffset createdAt, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("catering_orders", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO catering_orders (id, booking_id, catering_item_id, headcount, notes, status, created_at, cancelled_at)
            VALUES (@id, @booking, @item, @headcount, NULL, 'Active', @created, NULL)
            """,
            connection);
        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("booking", bookingId);
        command.Parameters.AddWithValue("item", itemId);
        command.Parameters.AddWithValue("headcount", headcount);
        command.Parameters.AddWithValue("created", createdAt);
        await command.ExecuteNonQueryAsync(ct);
    }

    public static async Task<IReadOnlyList<CateringOrderRow>> OrdersForBookingAsync(ApiFactory factory, Guid bookingId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("catering_orders", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT id, catering_item_id, headcount, notes, status, cancelled_at FROM catering_orders WHERE booking_id = @id ORDER BY created_at, id",
            connection);
        command.Parameters.AddWithValue("id", bookingId);
        var rows = new List<CateringOrderRow>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(new CateringOrderRow(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.GetInt32(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetFieldValue<DateTimeOffset>(5)));
        }

        return rows;
    }

    /// <summary>Every order in the class's database: a refused booking must leave this unchanged.</summary>
    public static async Task<long> CountOrdersAsync(ApiFactory factory, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("catering_orders", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM catering_orders", connection);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }
}
