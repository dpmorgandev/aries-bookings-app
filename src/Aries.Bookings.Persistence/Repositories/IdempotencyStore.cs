using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>
/// <c>idempotency_keys</c> (data-model C12). Every method is its own statement, run at once on its own short-lived context
/// (so its own connection, in autocommit) and never part of a use case's <see cref="IUnitOfWork"/> save or transaction, so a
/// retry's bookkeeping can't ride on, or roll back with, the write, even when the write's transaction is dead.
/// </summary>
internal sealed class IdempotencyStore(IDbContextFactory<BookingsDbContext> contexts) : IIdempotencyStore
{
    public async Task DeleteExpiredAsync(Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        await db.Set<IdempotencyKeyRecord>()
            .Where(row => row.UserId == userId && row.ExpiresAt <= now)
            .ExecuteDeleteAsync(ct);
    }

    public async Task<IdempotencyEntry?> FindAsync(Guid userId, string key, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        var row = await db.Set<IdempotencyKeyRecord>().AsNoTracking()
            .SingleOrDefaultAsync(stored => stored.UserId == userId && stored.Key == key, ct);
        return row is null ? null : ToEntry(row);
    }

    public async Task<bool> TryInsertAsync(IdempotencyEntry entry, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        // ON CONFLICT DO NOTHING is the 23505 of a concurrent insert of the same (user, key), answered without an exception.
        var inserted = await db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO idempotency_keys (user_id, "key", method, route, request_hash, status_code, location, response_body, created_at, expires_at)
            VALUES ({entry.UserId}, {entry.Key}, {entry.Method}, {entry.Route}, {entry.RequestHash}, {entry.StatusCode}, {entry.Location}, {entry.ResponseBody}, {entry.CreatedAt}, {entry.ExpiresAt})
            ON CONFLICT (user_id, "key") DO NOTHING
            """,
            ct);
        return inserted == 1;
    }

    public async Task ReplaceAsync(IdempotencyEntry entry, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        await db.Set<IdempotencyKeyRecord>()
            .Where(row => row.UserId == entry.UserId && row.Key == entry.Key)
            .ExecuteUpdateAsync(
                set => set
                    .SetProperty(row => row.Method, entry.Method)
                    .SetProperty(row => row.Route, entry.Route)
                    .SetProperty(row => row.RequestHash, entry.RequestHash)
                    .SetProperty(row => row.StatusCode, entry.StatusCode)
                    .SetProperty(row => row.Location, entry.Location)
                    .SetProperty(row => row.ResponseBody, entry.ResponseBody)
                    .SetProperty(row => row.CreatedAt, entry.CreatedAt)
                    .SetProperty(row => row.ExpiresAt, entry.ExpiresAt),
                ct);
    }

    public async Task CompleteAsync(Guid userId, string key, int statusCode, string? location, string responseBody, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        await db.Set<IdempotencyKeyRecord>()
            .Where(row => row.UserId == userId && row.Key == key)
            .ExecuteUpdateAsync(
                set => set
                    .SetProperty(row => row.StatusCode, statusCode)
                    .SetProperty(row => row.Location, location)
                    .SetProperty(row => row.ResponseBody, responseBody),
                ct);
    }

    public async Task DeleteAsync(Guid userId, string key, CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        await db.Set<IdempotencyKeyRecord>()
            .Where(row => row.UserId == userId && row.Key == key)
            .ExecuteDeleteAsync(ct);
    }

    private static IdempotencyEntry ToEntry(IdempotencyKeyRecord row) => new(
        row.UserId, row.Key, row.Method, row.Route, row.RequestHash, row.StatusCode, row.Location, row.ResponseBody, row.CreatedAt, row.ExpiresAt);
}
