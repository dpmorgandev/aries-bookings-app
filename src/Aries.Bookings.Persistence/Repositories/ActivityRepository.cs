using System.Text.Json;
using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Persistence.Records;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>
/// AUDIT-2's read of <c>audit_entries</c> (data-model C8). Filters, order and paging run in the database; the people and
/// entity labels of the page's entries are read in one query per kind, however many entries there are (no N+1).
/// </summary>
internal sealed class ActivityRepository(BookingsDbContext db) : IActivityRepository
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private sealed record ChangeValues(string? Before, string? After);

    public async Task<Page<ActivityEntryView>> ListAsync(ActivityQuery query, CancellationToken ct)
    {
        var channel = query.Channel?.ToString();
        var from = query.From is { } fromDate ? OfficeTime.StartOfDay(fromDate) : (DateTimeOffset?)null;
        var before = query.To is { } toDate && toDate < DateOnly.MaxValue ? OfficeTime.StartOfDay(toDate.AddDays(1)) : (DateTimeOffset?)null;
        var matching = db.Set<AuditEntryRecord>()
            .AsNoTracking()
            .Where(entry => query.UserId == null || entry.ActorUserId == query.UserId || entry.OnBehalfOfUserId == query.UserId)
            .Where(entry => query.EntityType == null || entry.EntityType == query.EntityType)
            .Where(entry => query.EntityId == null || entry.EntityId == query.EntityId || entry.ResourceId == query.EntityId)
            .Where(entry => query.Action == null || entry.Action == query.Action)
            .Where(entry => channel == null || entry.Channel == channel)
            .Where(entry => from == null || entry.OccurredAt >= from)
            .Where(entry => before == null || entry.OccurredAt < before);

        var totalCount = await matching.CountAsync(ct);
        var records = await matching
            .OrderByDescending(entry => entry.OccurredAt)
            .ThenByDescending(entry => entry.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);
        var people = await PeopleAsync(records, ct);
        var labels = await EntityLabels.ReadAsync(db, records, ct);
        var prompts = await PromptsAsync(records, ct);
        return new Page<ActivityEntryView>(
            [.. records.Select(record => ToView(record, people, labels, prompts))], query.PageNumber, query.PageSize, totalCount);
    }

    /// <summary>The text of the message behind each assistant entry of the page (AUDIT-4, assistant C11), in one query.</summary>
    private async Task<Dictionary<Guid, string>> PromptsAsync(IReadOnlyList<AuditEntryRecord> records, CancellationToken ct)
    {
        var ids = records.Select(record => record.AssistantMessageId).OfType<Guid>().Distinct().ToList();
        return await db.Set<AssistantMessageRecord>()
            .AsNoTracking()
            .Where(message => ids.Contains(message.Id))
            .ToDictionaryAsync(message => message.Id, message => message.Text, ct);
    }

    private async Task<Dictionary<Guid, UserSummary>> PeopleAsync(IReadOnlyList<AuditEntryRecord> records, CancellationToken ct)
    {
        var ids = records
            .SelectMany(record => new[] { record.ActorUserId, record.OnBehalfOfUserId })
            .OfType<Guid>()
            .Distinct()
            .ToList();
        return await db.Set<UserRecord>()
            .AsNoTracking()
            .Where(user => ids.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => new UserSummary(user.Id, user.Name), ct);
    }

    private static ActivityEntryView ToView(
        AuditEntryRecord record,
        IReadOnlyDictionary<Guid, UserSummary> people,
        IReadOnlyDictionary<long, string> labels,
        IReadOnlyDictionary<Guid, string> prompts) =>
        new(
            record.Id,
            new AuditEntry(
                record.OccurredAt,
                record.ActorUserId,
                record.OnBehalfOfUserId,
                Enum.Parse<Channel>(record.Channel),
                record.Action,
                record.EntityType,
                record.EntityId,
                record.ResourceId,
                record.ResourceTypeCode,
                Changes(record.Changes),
                record.Reason,
                record.AssistantMessageId),
            record.ActorUserId is { } actor ? people.GetValueOrDefault(actor) : null,
            record.OnBehalfOfUserId is { } onBehalfOf ? people.GetValueOrDefault(onBehalfOf) : null,
            labels.GetValueOrDefault(record.Id),
            record.AssistantMessageId is { } messageId ? prompts.GetValueOrDefault(messageId) : null);

    private static IReadOnlyList<FieldChange> Changes(string json) =>
    [
        .. (JsonSerializer.Deserialize<Dictionary<string, ChangeValues>>(json, Json) ?? [])
            .Select(change => new FieldChange(change.Key, change.Value.Before, change.Value.After)),
    ];
}
