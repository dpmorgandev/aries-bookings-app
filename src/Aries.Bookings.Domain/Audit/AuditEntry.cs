namespace Aries.Bookings.Domain.Audit;

/// <summary>One append-only history row (AUDIT-1), written in the same save as the change it records.</summary>
public sealed record AuditEntry(
    DateTimeOffset OccurredAt,
    Guid? ActorUserId,
    Guid? OnBehalfOfUserId,
    Channel Channel,
    string Action,
    string EntityType,
    Guid EntityId,
    Guid? ResourceId,
    string? ResourceTypeCode,
    IReadOnlyList<FieldChange> Changes,
    string? Reason,
    Guid? AssistantMessageId);
