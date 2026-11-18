namespace Aries.Bookings.Services.Ports;

/// <summary>
/// The <c>idempotency_keys</c> table (data-model C12). Each method is its own small save, never part of a use case's
/// unit of work (architecture C16).
/// </summary>
public interface IIdempotencyStore
{
    /// <summary>Deletes this user's rows whose <c>ExpiresAt</c> is at or before <paramref name="now"/>.</summary>
    Task DeleteExpiredAsync(Guid userId, DateTimeOffset now, CancellationToken ct);

    Task<IdempotencyEntry?> FindAsync(Guid userId, string key, CancellationToken ct);

    /// <summary>A lone insert; false when the (user, key) row exists already (a concurrent insert's 23505).</summary>
    Task<bool> TryInsertAsync(IdempotencyEntry entry, CancellationToken ct);

    /// <summary>Takes over an abandoned row: the stored (user, key) row becomes <paramref name="entry"/>.</summary>
    Task ReplaceAsync(IdempotencyEntry entry, CancellationToken ct);

    Task CompleteAsync(Guid userId, string key, int statusCode, string? location, string responseBody, CancellationToken ct);

    Task DeleteAsync(Guid userId, string key, CancellationToken ct);
}
