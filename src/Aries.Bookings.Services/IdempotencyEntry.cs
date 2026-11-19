namespace Aries.Bookings.Services;

/// <summary>One <c>idempotency_keys</c> row (data-model C12). <c>StatusCode</c> null means the first request is still running.</summary>
public sealed record IdempotencyEntry(
    Guid UserId,
    string Key,
    string Method,
    string Route,
    string RequestHash,
    int? StatusCode,
    string? Location,
    string? ResponseBody,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt);
