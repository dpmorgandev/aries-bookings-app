using System.Threading.RateLimiting;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C9: 20 messages per user in 10 minutes, on the built-in rate limiter partitioned by the user's id (the
/// token's <c>sub</c>). It is asked from the message use case, after the conversation's own turn limit, so a message
/// refused for that reason spends no permit.
/// </summary>
public sealed class AssistantRateLimiter : IDisposable
{
    private const int MessagesPer10Minutes = 20;

    private readonly PartitionedRateLimiter<Guid> limiter = PartitionedRateLimiter.Create<Guid, Guid>(userId =>
        RateLimitPartition.GetFixedWindowLimiter(
            userId,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = MessagesPer10Minutes,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
            }));

    /// <summary>Takes one permit for the user; null when granted, else how long until one frees.</summary>
    public TimeSpan? TryAcquire(Guid userId)
    {
        using var lease = limiter.AttemptAcquire(userId);
        if (lease.IsAcquired)
        {
            return null;
        }

        return lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter) ? retryAfter : TimeSpan.FromMinutes(10);
    }

    public void Dispose() => limiter.Dispose();
}
