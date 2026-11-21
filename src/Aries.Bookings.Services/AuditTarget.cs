namespace Aries.Bookings.Services;

/// <summary>
/// What an audit entry is about: its <c>&lt;entity&gt;.&lt;verb&gt;</c> action, the entity, for AUDIT-2's filter its
/// resource, and on a type-default Constraint entry the type whose default changed (data-model C8).
/// </summary>
internal sealed record AuditTarget(string Action, string EntityType, Guid EntityId, Guid? ResourceId = null, string? ResourceTypeCode = null);
