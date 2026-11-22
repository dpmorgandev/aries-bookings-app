using Aries.Bookings.Api.Tests.Builders;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// The <c>bookings</c> table straight from SQL (data-model C4, C6): rows the API never wrote (past bookings, another
/// transaction's row) and what was committed. Each entry point first asserts the table exists, so a missing migration
/// fails on an assertion, not an SQL error.
/// </summary>
public static class BookingRows
{
    public const string ExclusionViolation = "23P01";
    public const string CheckViolation = "23514";

    private const string InsertSql =
        """
        INSERT INTO bookings (id, kind, resource_id, starts_at, ends_at, occupied_until, buffer_minutes, status,
                              for_user_id, made_by_user_id, attendees, seats_at_booking, title, reason, created_at,
                              cancelled_at, cancelled_by_user_id, cancellation_reason)
        VALUES (@id, @kind, @resource, @start, @end, @occupied, @buffer, @status,
                @forUser, @madeBy, @attendees, @seats, @title, @reason, @created,
                @cancelledAt, @cancelledBy, @cancellationReason)
        """;

    public static async Task InsertAsync(ApiFactory factory, TestBooking booking, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await InsertAsync(connection, null, booking, ct);
    }

    public static async Task InsertAsync(NpgsqlConnection connection, NpgsqlTransaction? transaction, TestBooking booking, CancellationToken ct)
    {
        await using var command = new NpgsqlCommand(InsertSql, connection, transaction);
        command.Parameters.AddWithValue("id", booking.Id);
        command.Parameters.AddWithValue("kind", booking.Kind);
        command.Parameters.AddWithValue("resource", booking.ResourceId);
        command.Parameters.AddWithValue("start", booking.Start);
        command.Parameters.AddWithValue("end", booking.End);
        command.Parameters.AddWithValue("occupied", booking.OccupiedUntil);
        command.Parameters.AddWithValue("buffer", booking.BufferMinutes);
        command.Parameters.AddWithValue("status", booking.Status);
        command.Parameters.Add(new NpgsqlParameter<Guid?>("forUser", booking.ForUserId));
        command.Parameters.AddWithValue("madeBy", booking.MadeByUserId);
        command.Parameters.Add(new NpgsqlParameter<int?>("attendees", booking.Attendees));
        command.Parameters.Add(new NpgsqlParameter<int?>("seats", booking.SeatsAtBooking));
        command.Parameters.Add(new NpgsqlParameter<string?>("title", booking.Title));
        command.Parameters.Add(new NpgsqlParameter<string?>("reason", booking.Reason));
        command.Parameters.AddWithValue("created", booking.CreatedAt);
        command.Parameters.Add(new NpgsqlParameter<DateTimeOffset?>("cancelledAt", booking.CancelledAt));
        command.Parameters.Add(new NpgsqlParameter<Guid?>("cancelledBy", booking.CancelledByUserId));
        command.Parameters.Add(new NpgsqlParameter<string?>("cancellationReason", booking.CancellationReason));
        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>Inserts the row and returns Postgres's refusal (SQLSTATE and constraint), or null if it went in.</summary>
    public static async Task<PostgresException?> TryInsertAsync(ApiFactory factory, TestBooking booking, CancellationToken ct)
    {
        try
        {
            await InsertAsync(factory, booking, ct);
            return null;
        }
        catch (PostgresException refused)
        {
            return refused;
        }
    }

    /// <summary>Runs one statement (<c>@id</c> bound) on the table and returns Postgres's refusal, or null.</summary>
    public static async Task<PostgresException?> TryExecuteAsync(ApiFactory factory, string sql, Guid id, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);
        try
        {
            await command.ExecuteNonQueryAsync(ct);
            return null;
        }
        catch (PostgresException refused)
        {
            return refused;
        }
    }

    /// <summary>Active (<c>Pending</c> or <c>Confirmed</c>) rows of this kind on the resource that overlap <c>[from, to)</c>.</summary>
    public static async Task<long> CountActiveAsync(
        ApiFactory factory, Guid resourceId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct, string kind = "Booking")
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            """
            SELECT count(*) FROM bookings
            WHERE resource_id = @resource AND kind = @kind AND status IN ('Pending', 'Confirmed')
              AND starts_at < @to AND occupied_until > @from
            """,
            connection);
        command.Parameters.AddWithValue("resource", resourceId);
        command.Parameters.AddWithValue("kind", kind);
        command.Parameters.AddWithValue("from", from);
        command.Parameters.AddWithValue("to", to);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    /// <summary>Every row on the resource, any kind or status: a refused write must leave this unchanged.</summary>
    public static async Task<long> CountOnResourceAsync(ApiFactory factory, Guid resourceId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM bookings WHERE resource_id = @resource", connection);
        command.Parameters.AddWithValue("resource", resourceId);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    /// <summary>The row's stored status, or null when there is no such row.</summary>
    public static async Task<string?> StatusAsync(ApiFactory factory, Guid id, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT status FROM bookings WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        return await command.ExecuteScalarAsync(ct) as string;
    }

    /// <summary>Every row in the class's database with this stored status, any kind (BOOK-7: how many are <c>Released</c>).</summary>
    public static async Task<long> CountWithStatusAsync(ApiFactory factory, string status, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM bookings WHERE status = @status", connection);
        command.Parameters.AddWithValue("status", status);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    /// <summary>BOOK-7: sets the row's <c>checked_in_at</c> (data-model C6), for a booking a test needs already checked in.</summary>
    public static async Task SetCheckedInAtAsync(ApiFactory factory, Guid id, DateTimeOffset at, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("UPDATE bookings SET checked_in_at = @at WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("at", at);
        Assert.Equal(1, await command.ExecuteNonQueryAsync(ct));
    }

    /// <summary>BOOK-7: the row's stored <c>checked_in_at</c>, or null when it was never checked in.</summary>
    public static async Task<DateTimeOffset?> CheckedInAtAsync(ApiFactory factory, Guid id, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT checked_in_at FROM bookings WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(ct);
        Assert.True(await reader.ReadAsync(ct), $"No bookings row {id}.");
        return reader.IsDBNull(0) ? null : reader.GetFieldValue<DateTimeOffset>(0);
    }

    /// <summary>The row's stored CON-7 buffer and <c>occupied_until</c> (data-model C4), or null when there is no such row.</summary>
    public static async Task<(int BufferMinutes, DateTimeOffset OccupiedUntil)?> BufferAsync(ApiFactory factory, Guid id, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT buffer_minutes, occupied_until FROM bookings WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? (reader.GetInt32(0), reader.GetFieldValue<DateTimeOffset>(1)) : null;
    }
}
