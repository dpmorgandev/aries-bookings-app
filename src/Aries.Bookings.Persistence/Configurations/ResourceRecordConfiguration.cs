using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

internal sealed class ResourceRecordConfiguration : IEntityTypeConfiguration<ResourceRecord>
{
    public void Configure(EntityTypeBuilder<ResourceRecord> builder)
    {
        builder.ToTable("resources", table => table.HasCheckConstraint("ck_resources_seats", "seats IS NULL OR seats > 0"));
        builder.HasKey(resource => resource.Id);
        builder.Property(resource => resource.TypeCode).IsRequired();
        builder.Property(resource => resource.Name).IsRequired();
        builder.Property(resource => resource.NameKey).IsRequired();
        builder.Property(resource => resource.Location).IsRequired();
        builder.Property(resource => resource.Description).IsRequired();
        builder.Property(resource => resource.Features).HasDefaultValueSql("'{}'");
        builder.Property(resource => resource.CreatedAt).IsRequired();
        builder.Property(resource => resource.Version).IsRowVersion();
        builder.HasOne<ResourceTypeRecord>()
            .WithMany()
            .HasForeignKey(resource => resource.TypeCode)
            .HasConstraintName("fk_resources_type")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(resource => new { resource.TypeCode, resource.NameKey }).IsUnique().HasDatabaseName("ux_resources_type_name");
    }
}
