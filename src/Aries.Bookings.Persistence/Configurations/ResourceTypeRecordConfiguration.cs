using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

internal sealed class ResourceTypeRecordConfiguration : IEntityTypeConfiguration<ResourceTypeRecord>
{
    public void Configure(EntityTypeBuilder<ResourceTypeRecord> builder)
    {
        builder.ToTable("resource_types");
        builder.HasKey(type => type.Code);
        builder.Property(type => type.Name).IsRequired();

        // Catering is not a bookable type: its row only holds catering's constraint defaults (data-model C6).
        builder.HasData(
            new ResourceTypeRecord { Code = "Room", Name = "Room", IsTimeExclusive = true, HasSeats = true, HasFeatures = true, HasPlate = false },
            new ResourceTypeRecord { Code = "Car", Name = "Car", IsTimeExclusive = true, HasSeats = true, HasFeatures = false, HasPlate = true },
            new ResourceTypeRecord { Code = "Catering", Name = "Catering", IsTimeExclusive = false, HasSeats = false, HasFeatures = false, HasPlate = false });
    }
}
