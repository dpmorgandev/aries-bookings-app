using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

/// <summary><c>catering_orders</c> (data-model C6): an order is a child of its room booking and is cancelled with it.</summary>
internal sealed class CateringOrderRecordConfiguration : IEntityTypeConfiguration<CateringOrderRecord>
{
    public void Configure(EntityTypeBuilder<CateringOrderRecord> builder)
    {
        builder.ToTable("catering_orders", table =>
        {
            table.HasCheckConstraint("ck_catering_orders_headcount", "headcount > 0");
            table.HasCheckConstraint("ck_catering_orders_status", "status IN ('Active', 'Cancelled')");
        });
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Status).IsRequired();
        builder.Property(order => order.CreatedAt).IsRequired();
        builder.HasOne<BookingRecord>()
            .WithMany()
            .HasForeignKey(order => order.BookingId)
            .HasConstraintName("fk_catering_orders_booking")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<CateringItemRecord>()
            .WithMany()
            .HasForeignKey(order => order.CateringItemId)
            .HasConstraintName("fk_catering_orders_item")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(order => order.BookingId).HasDatabaseName("ix_catering_orders_booking_id");
    }
}
