using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class IdempotencyService(IIdempotencyStore store, TimeProvider clock, IdempotencyOptions options) : IIdempotencyService
{
    /// <summary>A first request with no answer yet this young is still running; an older one was abandoned (architecture C16.2).</summary>
    private static readonly TimeSpan AbandonedAfter = TimeSpan.FromMinutes(2);

    public async Task<IdempotencyReservation> ReserveAsync(
        Actor actor, string key, string method, string path, string requestHash, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        await store.DeleteExpiredAsync(actor.UserId, now, ct);

        var stored = await store.FindAsync(actor.UserId, key, ct);
        if (stored is null)
        {
            return await InsertAsync(NewEntry(actor, key, method, path, requestHash, now), ct);
        }

        if (stored.RequestHash != requestHash)
        {
            return new IdempotencyReservation.KeyReused();
        }

        if (stored.StatusCode is { } statusCode)
        {
            return new IdempotencyReservation.Replay(statusCode, stored.Location, stored.ResponseBody!);
        }

        if (now - stored.CreatedAt < AbandonedAfter)
        {
            return new IdempotencyReservation.InProgress();
        }

        await store.ReplaceAsync(NewEntry(actor, key, method, path, requestHash, now), ct);
        return new IdempotencyReservation.Reserved();
    }

    public Task CompleteAsync(Actor actor, string key, int statusCode, string? location, string responseBody, CancellationToken ct) =>
        store.CompleteAsync(actor.UserId, key, statusCode, location, responseBody, ct);

    public Task ReleaseAsync(Actor actor, string key, CancellationToken ct) => store.DeleteAsync(actor.UserId, key, ct);

    /// <summary>A false insert is a concurrent request's insert of the same (user, key): that one is the first, this one waits.</summary>
    private async Task<IdempotencyReservation> InsertAsync(IdempotencyEntry entry, CancellationToken ct) =>
        await store.TryInsertAsync(entry, ct) ? new IdempotencyReservation.Reserved() : new IdempotencyReservation.InProgress();

    private IdempotencyEntry NewEntry(Actor actor, string key, string method, string path, string requestHash, DateTimeOffset now) =>
        new(actor.UserId, key, method, path, requestHash, StatusCode: null, Location: null, ResponseBody: null, now, now.AddHours(options.Hours));
}
