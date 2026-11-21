namespace Aries.Bookings.Persistence.Records;

internal sealed class AuditEntryRecord
{
    public long Id { get; set; }

    public DateTimeOffset OccurredAt { get; set; }

    public Guid? ActorUserId { get; set; }

    public Guid? OnBehalfOfUserId { get; set; }

    public string Channel { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty;

    public string EntityType { get; set; } = string.Empty;

    public Guid EntityId { get; set; }

    public Guid? ResourceId { get; set; }

    /// <summary>Set only on a type-default Constraint entry: the type whose default changed (data-model C8).</summary>
    public string? ResourceTypeCode { get; set; }

    /// <summary>The <c>jsonb</c> <c>{"&lt;field&gt;": {"before": …, "after": …}}</c>, held as text (data-model C11).</summary>
    public string Changes { get; set; } = "{}";

    public string? Reason { get; set; }

    public Guid? AssistantMessageId { get; set; }
}
