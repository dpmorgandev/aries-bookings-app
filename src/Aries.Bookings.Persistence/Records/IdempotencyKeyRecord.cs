namespace Aries.Bookings.Persistence.Records;

internal sealed class IdempotencyKeyRecord
{
    public Guid UserId { get; set; }

    public string Key { get; set; } = string.Empty;

    public string Method { get; set; } = string.Empty;

    public string Route { get; set; } = string.Empty;

    public string RequestHash { get; set; } = string.Empty;

    public int? StatusCode { get; set; }

    public string? Location { get; set; }

    public string? ResponseBody { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }
}
