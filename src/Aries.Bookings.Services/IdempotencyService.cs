using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services;

public sealed class IdempotencyService : IIdempotencyService
{
    public IdempotencyService(IIdempotencyStore store, TimeProvider clock, IdempotencyOptions options) =>
        throw new NotImplementedException();

    public Task<IdempotencyReservation> ReserveAsync(
        Actor actor, string key, string method, string path, string requestHash, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task CompleteAsync(Actor actor, string key, int statusCode, string? location, string responseBody, CancellationToken ct) =>
        throw new NotImplementedException();

    public Task ReleaseAsync(Actor actor, string key, CancellationToken ct) => throw new NotImplementedException();
}
