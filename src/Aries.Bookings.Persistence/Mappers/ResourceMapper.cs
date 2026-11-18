using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Persistence.Records;
using Riok.Mapperly.Abstractions;

namespace Aries.Bookings.Persistence.Mappers;

[Mapper]
internal static partial class ResourceMapper
{
    /// <summary>For an add. The repository sets <c>NameKey</c> and <c>CreatedAt</c>; <c>Version</c> (xmin) belongs to the database.</summary>
    [MapperIgnoreTarget(nameof(ResourceRecord.NameKey))]
    [MapperIgnoreTarget(nameof(ResourceRecord.CreatedAt))]
    [MapperIgnoreTarget(nameof(ResourceRecord.Version))]
    public static partial ResourceRecord ToRecord(Resource resource);

    [MapperIgnoreTarget(nameof(ResourceRecord.NameKey))]
    [MapperIgnoreTarget(nameof(ResourceRecord.CreatedAt))]
    [MapperIgnoreTarget(nameof(ResourceRecord.Version))]
    public static partial void Apply(Resource resource, ResourceRecord record);

    public static Resource ToDomain(ResourceRecord record) => Resource.Restore(
        record.Id,
        record.TypeCode,
        record.Name,
        record.Location,
        record.Description,
        record.Seats,
        record.Features.Select(Enum.Parse<RoomFeature>).ToHashSet(),
        record.Plate,
        record.IsRetired,
        record.RetiredAt);
}
