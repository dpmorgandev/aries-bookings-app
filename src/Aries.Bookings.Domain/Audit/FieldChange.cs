namespace Aries.Bookings.Domain.Audit;

public sealed record FieldChange(string Field, string? Before, string? After);
