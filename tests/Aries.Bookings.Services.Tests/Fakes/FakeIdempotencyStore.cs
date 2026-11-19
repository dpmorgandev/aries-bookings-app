using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>The <c>idempotency_keys</c> table in memory: primary key (user, key), as data-model C12.</summary>
public sealed class FakeIdempotencyStore : IIdempotencyStore
{
    private readonly Dictionary<(Guid UserId, string Key), IdempotencyEntry> rows = [];

    public IReadOnlyCollection<IdempotencyEntry> Rows => rows.Values;

    /// <summary>When set, a concurrent request inserts the same (user, key) just before the next insert (its 23505).</summary>
    public IdempotencyEntry? CompetingInsert { get; set; }

    public IdempotencyEntry? Row(Guid userId, string key) => rows.GetValueOrDefault((userId, key));

    public void Seed(IdempotencyEntry entry) => rows[(entry.UserId, entry.Key)] = entry;

    public Task DeleteExpiredAsync(Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        foreach (var expired in rows.Values.Where(row => row.UserId == userId && row.ExpiresAt <= now).ToList())
        {
            rows.Remove((expired.UserId, expired.Key));
        }

        return Task.CompletedTask;
    }

    public Task<IdempotencyEntry?> FindAsync(Guid userId, string key, CancellationToken ct) =>
        Task.FromResult(Row(userId, key));

    public Task<bool> TryInsertAsync(IdempotencyEntry entry, CancellationToken ct)
    {
        if (CompetingInsert is { } competitor)
        {
            CompetingInsert = null;
            Seed(competitor);
        }

        return Task.FromResult(rows.TryAdd((entry.UserId, entry.Key), entry));
    }

    public Task ReplaceAsync(IdempotencyEntry entry, CancellationToken ct)
    {
        rows[(entry.UserId, entry.Key)] = entry;
        return Task.CompletedTask;
    }

    public Task CompleteAsync(Guid userId, string key, int statusCode, string? location, string responseBody, CancellationToken ct)
    {
        rows[(userId, key)] = rows[(userId, key)] with { StatusCode = statusCode, Location = location, ResponseBody = responseBody };
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid userId, string key, CancellationToken ct)
    {
        rows.Remove((userId, key));
        return Task.CompletedTask;
    }
}
