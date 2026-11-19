namespace Aries.Bookings.Services;

/// <summary>API-5 for the <c>[Idempotent]</c> filter, over the <c>IIdempotencyStore</c> port (architecture C16).</summary>
public interface IIdempotencyService
{
    Task<IdempotencyReservation> ReserveAsync(
        Actor actor, string key, string method, string path, string requestHash, CancellationToken ct);

    Task CompleteAsync(Actor actor, string key, int statusCode, string? location, string responseBody, CancellationToken ct);

    Task ReleaseAsync(Actor actor, string key, CancellationToken ct);
}
