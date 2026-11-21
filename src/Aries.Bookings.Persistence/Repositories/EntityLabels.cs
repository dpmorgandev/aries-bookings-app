using System.Globalization;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;

namespace Aries.Bookings.Persistence.Repositories;

/// <summary>
/// The <c>entityLabel</c> of activity entries (api-contract C8.8): what a person reads in place of an entity id, such as
/// <c>Board Room 03/12/2026 10:00–12:00</c> for a booking. One query per kind of entity on the page, never one per entry.
/// An entity gone from its table (a removed constraint row) has the label of the scope its entry names.
/// </summary>
internal static class EntityLabels
{
    public static async Task<IReadOnlyDictionary<long, string>> ReadAsync(
        BookingsDbContext db, IReadOnlyList<AuditEntryRecord> records, CancellationToken ct)
    {
        var bookingLabels = await BookingLabelsAsync(db, IdsOf(records, "Booking", "Block"), ct);
        var resourceNames = await ResourceNamesAsync(db, records, ct);
        var userNames = await UserNamesAsync(db, IdsOf(records, "User"), ct);
        var itemNames = await ItemNamesAsync(db, IdsOf(records, "CateringItem"), ct);
        var orderItemNames = await OrderItemNamesAsync(db, IdsOf(records, "CateringOrder"), ct);

        string? Label(AuditEntryRecord record) => record.EntityType switch
        {
            "Booking" or "Block" => bookingLabels.GetValueOrDefault(record.EntityId),
            "Resource" => resourceNames.GetValueOrDefault(record.EntityId),
            "Constraint" => record.ResourceId is { } resourceId
                ? resourceNames.GetValueOrDefault(resourceId)
                : $"{record.ResourceTypeCode} defaults",
            "User" => userNames.GetValueOrDefault(record.EntityId),
            "CateringItem" => itemNames.GetValueOrDefault(record.EntityId),
            "CateringOrder" => orderItemNames.GetValueOrDefault(record.EntityId),
            _ => null,
        };

        return records
            .Select(record => (record.Id, Label: Label(record)))
            .Where(pair => pair.Label is not null)
            .ToDictionary(pair => pair.Id, pair => pair.Label!);
    }

    private static List<Guid> IdsOf(IReadOnlyList<AuditEntryRecord> records, params string[] entityTypes) =>
        [.. records.Where(record => entityTypes.Contains(record.EntityType)).Select(record => record.EntityId).Distinct()];

    private static async Task<Dictionary<Guid, string>> BookingLabelsAsync(BookingsDbContext db, List<Guid> ids, CancellationToken ct)
    {
        var rows = await (
            from booking in db.Set<BookingRecord>().AsNoTracking()
            join resource in db.Set<ResourceRecord>() on booking.ResourceId equals resource.Id
            where ids.Contains(booking.Id)
            select new { booking.Id, resource.Name, booking.StartsAt, booking.EndsAt }).ToListAsync(ct);
        return rows.ToDictionary(row => row.Id, row => $"{row.Name} {Slot(row.StartsAt, row.EndsAt)}");
    }

    private static async Task<Dictionary<Guid, string>> ResourceNamesAsync(
        BookingsDbContext db, IReadOnlyList<AuditEntryRecord> records, CancellationToken ct)
    {
        var ids = records
            .Where(record => record.EntityType == "Resource" || (record.EntityType == "Constraint" && record.ResourceId is not null))
            .Select(record => record.EntityType == "Resource" ? record.EntityId : record.ResourceId!.Value)
            .Distinct()
            .ToList();
        return await db.Set<ResourceRecord>().AsNoTracking().Where(resource => ids.Contains(resource.Id)).ToDictionaryAsync(resource => resource.Id, resource => resource.Name, ct);
    }

    private static Task<Dictionary<Guid, string>> UserNamesAsync(BookingsDbContext db, List<Guid> ids, CancellationToken ct) =>
        db.Set<UserRecord>().AsNoTracking().Where(user => ids.Contains(user.Id)).ToDictionaryAsync(user => user.Id, user => user.Name, ct);

    private static Task<Dictionary<Guid, string>> ItemNamesAsync(BookingsDbContext db, List<Guid> ids, CancellationToken ct) =>
        db.Set<CateringItemRecord>().AsNoTracking().Where(item => ids.Contains(item.Id)).ToDictionaryAsync(item => item.Id, item => item.Name, ct);

    private static Task<Dictionary<Guid, string>> OrderItemNamesAsync(BookingsDbContext db, List<Guid> ids, CancellationToken ct) =>
        (from order in db.Set<CateringOrderRecord>().AsNoTracking()
         join item in db.Set<CateringItemRecord>() on order.CateringItemId equals item.Id
         where ids.Contains(order.Id)
         select new { order.Id, item.Name }).ToDictionaryAsync(row => row.Id, row => row.Name, ct);

    /// <summary>A slot as UX-1 shows it: <c>03/12/2026 10:00–12:00</c>, or both ends in full when it spans days.</summary>
    private static string Slot(DateTimeOffset start, DateTimeOffset end) => OfficeTime.DateOf(start) == OfficeTime.DateOf(end)
        ? $"{OfficeTime.Describe(start)}–{OfficeTime.ToLocal(end).ToString("HH:mm", CultureInfo.InvariantCulture)}"
        : $"{OfficeTime.Describe(start)}–{OfficeTime.Describe(end)}";
}
