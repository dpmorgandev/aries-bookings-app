using System.Text.Json;
using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>Stages the entry on the request's context; the use case's one save writes it with the change (AUDIT-1).</summary>
internal sealed class AuditLog(BookingsDbContext db) : IAuditLog
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private sealed record ChangeValues(string? Before, string? After);

    public void Add(AuditEntry entry) => db.Set<AuditEntryRecord>().Add(new AuditEntryRecord
    {
        OccurredAt = entry.OccurredAt,
        ActorUserId = entry.ActorUserId,
        OnBehalfOfUserId = entry.OnBehalfOfUserId,
        Channel = entry.Channel.ToString(),
        Action = entry.Action,
        EntityType = entry.EntityType,
        EntityId = entry.EntityId,
        ResourceId = entry.ResourceId,
        ResourceTypeCode = entry.ResourceTypeCode,
        Changes = ChangesJson(entry.Changes),
        Reason = entry.Reason,
        AssistantMessageId = entry.AssistantMessageId,
    });

    private static string ChangesJson(IReadOnlyList<FieldChange> changes) => JsonSerializer.Serialize(
        changes.ToDictionary(change => change.Field, change => new ChangeValues(change.Before, change.After)), Json);
}
