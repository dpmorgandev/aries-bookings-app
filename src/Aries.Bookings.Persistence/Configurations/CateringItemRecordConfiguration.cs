using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

/// <summary><c>catering_items</c> (data-model C6): RES-4's menu, a name unique case-insensitively through its normalised key.</summary>
internal sealed class CateringItemRecordConfiguration : IEntityTypeConfiguration<CateringItemRecord>
{
    public void Configure(EntityTypeBuilder<CateringItemRecord> builder)
    {
        builder.ToTable("catering_items");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Name).IsRequired();
        builder.Property(item => item.NameKey).IsRequired();
        builder.Property(item => item.Description).IsRequired();
        builder.HasIndex(item => item.NameKey).IsUnique().HasDatabaseName("ux_catering_items_name_key");
    }
}
