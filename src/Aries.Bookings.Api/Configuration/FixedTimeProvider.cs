namespace Aries.Bookings.Api.Configuration;

/// <summary>A clock that always reads the same instant: <c>Clock:FixedNow</c> in the E2e environment (architecture C10), so every date the UI check sees is known.</summary>
public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
