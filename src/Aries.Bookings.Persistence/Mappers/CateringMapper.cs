using Aries.Bookings.Domain.Bookings;
using Aries.Bookings.Persistence.Records;
using Riok.Mapperly.Abstractions;

namespace Aries.Bookings.Persistence.Mappers;

/// <summary>RES-4's menu items and orders ↔ their records (data-model C6, C11).</summary>
[Mapper]
internal static partial class CateringMapper
{
    /// <summary>For an add. The repository sets <c>NameKey</c> from <see cref="CateringItem.NormaliseName"/>.</summary>
    [MapperIgnoreTarget(nameof(CateringItemRecord.NameKey))]
    public static partial CateringItemRecord ToRecord(CateringItem item);

    [MapperIgnoreTarget(nameof(CateringItemRecord.NameKey))]
    public static partial void Apply(CateringItem item, CateringItemRecord record);

    public static CateringItem ToDomain(CateringItemRecord record) =>
        CateringItem.Restore(record.Id, record.Name, record.Description, record.IsRetired);

    public static partial CateringOrderRecord ToRecord(CateringOrder order);

    public static partial void Apply(CateringOrder order, CateringOrderRecord record);

    public static CateringOrder ToDomain(CateringOrderRecord record) => CateringOrder.Restore(
        record.Id,
        record.BookingId,
        record.CateringItemId,
        record.Headcount,
        record.Notes,
        Enum.Parse<CateringOrderStatus>(record.Status),
        record.CreatedAt,
        record.CancelledAt);
}
