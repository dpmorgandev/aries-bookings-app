namespace Aries.Bookings.Services;

/// <summary>What an audit entry is about: its <c>&lt;entity&gt;.&lt;verb&gt;</c> action, the entity and, for AUDIT-2's filter, its resource.</summary>
internal sealed record AuditTarget(string Action, string EntityType, Guid EntityId, Guid? ResourceId = null);
