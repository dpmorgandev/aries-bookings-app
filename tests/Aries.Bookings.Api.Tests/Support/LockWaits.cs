using System.Diagnostics;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Testing C6 (T1a): knows the API reached its insert because a session on the class's database waits on a lock.</summary>
public static class LockWaits
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    /// <summary>Polls <c>pg_stat_activity</c> every 50 ms, at most 10 s, until a session shows <c>wait_event_type = 'Lock'</c>.</summary>
    public static async Task AssertApiWaitsOnALockAsync(ApiFactory factory, Task<HttpResponseMessage> pending, CancellationToken ct)
    {
        await using var connection = await factory.OpenDatabaseAsync(ct);
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < Limit)
        {
            if (pending.IsCompleted)
            {
                var early = await pending;
                Assert.Fail($"The API answered {(int)early.StatusCode} before its insert ever waited on the uncommitted row.");
            }

            await using var command = new NpgsqlCommand(
                "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'",
                connection);
            if ((long)(await command.ExecuteScalarAsync(ct))! > 0)
            {
                return;
            }

            await Task.Delay(50, ct);
        }

        Assert.Fail("The API never waited on the uncommitted row within 10 s.");
    }

    /// <summary>
    /// Holds the owner's <c>users</c> row in an open transaction with <c>FOR NO KEY UPDATE</c>: a booking write's CON-8
    /// <c>FOR UPDATE</c> (architecture C7) waits on it until the transaction ends.
    /// </summary>
    public static async Task HoldUserRowAsync(NpgsqlConnection holder, NpgsqlTransaction transaction, Guid userId, CancellationToken ct)
    {
        await using var command = new NpgsqlCommand("SELECT 1 FROM users WHERE id = @id FOR NO KEY UPDATE", holder, transaction);
        command.Parameters.AddWithValue("id", userId);
        Assert.Equal(1, await command.ExecuteScalarAsync(ct));
    }

    /// <summary>The backends on the class's database that wait on a lock now.</summary>
    public static async Task<IReadOnlyList<int>> WaiterPidsAsync(NpgsqlConnection probe, CancellationToken ct)
    {
        await using var command = new NpgsqlCommand(
            "SELECT pid FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'", probe);
        var pids = new List<int>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            pids.Add(reader.GetInt32(0));
        }

        return pids;
    }

    /// <summary>Polls (at most 10 s) until no session on the class's database waits on a lock.</summary>
    public static async Task AwaitNoWaiterAsync(ApiFactory factory, string because, CancellationToken ct)
    {
        await using var probe = await factory.OpenDatabaseAsync(ct);
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < Limit)
        {
            if ((await WaiterPidsAsync(probe, ct)).Count == 0)
            {
                return;
            }

            await Task.Delay(50, ct);
        }

        Assert.Fail(because);
    }

    /// <summary>
    /// Sends <paramref name="send"/> while the test holds <paramref name="userId"/>'s row: once the request waits on the
    /// lock, the test ends its backend (<c>pg_terminate_backend</c>, waiting at most 5 s for it to go), then commits the
    /// hold. Returns the request's answer.
    /// </summary>
    public static async Task<HttpResponseMessage> SendWhileItsBackendIsEndedAsync(
        ApiFactory factory, Guid userId, Func<Task<HttpResponseMessage>> send, CancellationToken ct)
    {
        await using var holder = await factory.OpenDatabaseAsync(ct);
        await using var transaction = await holder.BeginTransactionAsync(ct);
        await HoldUserRowAsync(holder, transaction, userId, ct);

        var pending = send();
        await AssertApiWaitsOnALockAsync(factory, pending, ct);
        await using (var probe = await factory.OpenDatabaseAsync(ct))
        {
            var waiter = Assert.Single(await WaiterPidsAsync(probe, ct));
            await using var terminate = new NpgsqlCommand("SELECT pg_terminate_backend(@pid, 5000)", probe);
            terminate.Parameters.AddWithValue("pid", waiter);
            Assert.True((bool)(await terminate.ExecuteScalarAsync(ct))!, "The request's waiting backend ended within 5 s.");
        }

        await transaction.CommitAsync(ct);
        return await pending;
    }

    /// <summary>
    /// Sends <paramref name="send"/> while the test holds <paramref name="userId"/>'s row: once the request waits on the
    /// lock, the client cancels it. The request must end cancelled and its backend stop waiting within 10 s; then
    /// <paramref name="whileStillHeld"/> runs, and only after it does the test commit the hold.
    /// </summary>
    public static async Task CancelWhileItWaitsAsync(
        ApiFactory factory, Guid userId, Func<CancellationToken, Task<HttpResponseMessage>> send, Func<Task> whileStillHeld, CancellationToken ct)
    {
        await using var holder = await factory.OpenDatabaseAsync(ct);
        await using var transaction = await holder.BeginTransactionAsync(ct);
        await HoldUserRowAsync(holder, transaction, userId, ct);
        using var hangUp = CancellationTokenSource.CreateLinkedTokenSource(ct);

        var pending = send(hangUp.Token);
        await AssertApiWaitsOnALockAsync(factory, pending, ct);
        await hangUp.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        await AwaitNoWaiterAsync(
            factory, "The cancelled request still waits on the owner's row after 10 s: its CancellationToken never reached the write.", ct);
        await whileStillHeld();
        await transaction.CommitAsync(ct);
    }
}
