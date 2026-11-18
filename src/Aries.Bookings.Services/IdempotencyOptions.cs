namespace Aries.Bookings.Services;

/// <summary><c>Idempotency:Hours</c> (architecture C10): how long a stored response is replayed.</summary>
public sealed record IdempotencyOptions(int Hours);
