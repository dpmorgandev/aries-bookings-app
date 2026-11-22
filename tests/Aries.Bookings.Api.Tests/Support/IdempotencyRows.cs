using System.Diagnostics;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Data-model C12's <c>idempotency_keys</c>, read straight from the database (api-contract C11, architecture C16).</summary>
public static class IdempotencyRows
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    /// <summary>The rows for the user's key: <c>status_code</c> each, null while in progress.</summary>
    public static async Task<IReadOnlyList<int?>> StatusCodesAsync(ApiFactory factory, Guid userId, string key, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("idempotency_keys", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT status_code FROM idempotency_keys WHERE user_id = @user AND key = @key", connection);
        command.Parameters.AddWithValue("user", userId);
        command.Parameters.AddWithValue("key", key);
        var rows = new List<int?>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(reader.IsDBNull(0) ? null : reader.GetInt32(0));
        }

        return rows;
    }

    /// <summary>Polls (at most 10 s) until a failed first request's key is free again (api-contract C11.7: its row deleted).</summary>
    public static async Task AwaitFreedAsync(ApiFactory factory, Guid userId, string key, CancellationToken ct)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < Limit)
        {
            if ((await StatusCodesAsync(factory, userId, key, ct)).Count == 0)
            {
                return;
            }

            await Task.Delay(50, ct);
        }

        Assert.Fail($"The failed request's key {key} was never freed within 10 s (api-contract C11.7).");
    }
}
