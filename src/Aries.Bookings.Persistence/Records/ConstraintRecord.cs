namespace Aries.Bookings.Persistence.Records;

/// <summary>A row of <c>constraints</c> (data-model C3, C6): one per (scope, kind), the scope a resource or a type.</summary>
internal sealed class ConstraintRecord
{
    public Guid Id { get; set; }

    public string? ResourceTypeCode { get; set; }

    public Guid? ResourceId { get; set; }

    public string Kind { get; set; } = string.Empty;

    public int? Minutes { get; set; }

    public int? Days { get; set; }

    public int? Count { get; set; }

    public int[]? WindowDays { get; set; }

    public TimeOnly? WindowOpens { get; set; }

    public TimeOnly? WindowCloses { get; set; }

    public string[]? AllowedRoles { get; set; }

    public string? RequiredFlag { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
