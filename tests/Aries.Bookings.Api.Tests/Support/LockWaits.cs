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
}
