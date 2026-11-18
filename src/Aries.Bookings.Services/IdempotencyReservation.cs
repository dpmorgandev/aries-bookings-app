namespace Aries.Bookings.Services;

/// <summary>The four answers of <see cref="IIdempotencyService.ReserveAsync"/> (architecture C16.2).</summary>
public abstract record IdempotencyReservation
{
    /// <summary>Run the action, then complete or release the key.</summary>
    public sealed record Reserved : IdempotencyReservation;

    /// <summary>Return the stored first response with <c>Idempotent-Replayed: true</c>; the action doesn't run.</summary>
    public sealed record Replay(int StatusCode, string? Location, string ResponseBody) : IdempotencyReservation;

    /// <summary>409 <c>/problems/idempotency-key-in-progress</c> with <c>Retry-After: 2</c>.</summary>
    public sealed record InProgress : IdempotencyReservation;

    /// <summary>422 <c>/problems/idempotency-key-reused</c>.</summary>
    public sealed record KeyReused : IdempotencyReservation;
}
