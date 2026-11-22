using System.Globalization;
using Aries.Bookings.Domain.Audit;

namespace Aries.Bookings.Services;

/// <summary>Builds AUDIT-1's entries: who (the actor), when (the use case's <c>now</c>), what, why and how (the channel).</summary>
internal static class AuditEntries
{
    public static AuditEntry For(
        Actor actor,
        DateTimeOffset now,
        AuditTarget target,
        IReadOnlyList<FieldChange> changes,
        string? reason = null,
        Guid? onBehalfOfUserId = null) =>
        new(
            now,
            actor.IsSystem ? null : actor.UserId,
            onBehalfOfUserId,
            actor.Channel,
            target.Action,
            target.EntityType,
            target.EntityId,
            target.ResourceId,
            target.ResourceTypeCode,
            changes,
            reason,
            actor.AssistantMessageId);

    /// <summary>A boolean as the text an audit entry shows for it.</summary>
    public static string Text(bool value) => value ? "true" : "false";

    /// <summary>An instant as the text an audit entry shows for it: UTC, as on the wire.</summary>
    public static string Text(DateTimeOffset instant) =>
        instant.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    /// <summary>One change per field whose text differs; for a create <paramref name="before"/> is empty, so every set field shows.</summary>
    public static IReadOnlyList<FieldChange> Diff(
        IReadOnlyDictionary<string, string?> before, IReadOnlyDictionary<string, string?> after) =>
        [.. after
            .Where(field => before.GetValueOrDefault(field.Key) != field.Value)
            .Select(field => new FieldChange(field.Key, before.GetValueOrDefault(field.Key), field.Value))];
}
