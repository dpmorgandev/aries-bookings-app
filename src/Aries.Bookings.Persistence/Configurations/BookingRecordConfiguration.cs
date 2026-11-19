using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

/// <summary>
/// <c>bookings</c> (data-model C6). BOOK-1's <c>ex_bookings_no_overlap</c> and <c>ck_bookings_interval</c> are raw SQL
/// in the migration (data-model C4): EF can't model an exclusion constraint.
/// </summary>
internal sealed class BookingRecordConfiguration : IEntityTypeConfiguration<BookingRecord>
{
    public void Configure(EntityTypeBuilder<BookingRecord> builder)
    {
        builder.ToTable("bookings", table =>
        {
            table.HasCheckConstraint("ck_bookings_kind", "kind IN ('Booking', 'Block')");
            table.HasCheckConstraint("ck_bookings_status", "status IN ('Pending', 'Confirmed', 'Cancelled', 'Rejected', 'Released')");
            table.HasCheckConstraint("ck_bookings_block", "kind <> 'Block' OR (for_user_id IS NULL AND attendees IS NULL AND reason IS NOT NULL)");
            table.HasCheckConstraint("ck_bookings_booking", "kind <> 'Booking' OR for_user_id IS NOT NULL");
        });
        builder.HasKey(booking => booking.Id);
        builder.Property(booking => booking.Kind).IsRequired();
        builder.Property(booking => booking.Status).IsRequired();
        builder.Property(booking => booking.BufferMinutes).HasDefaultValue(0);
        builder.Property(booking => booking.CreatedAt).IsRequired();
        builder.Property(booking => booking.Version).IsRowVersion();
        builder.HasOne<ResourceRecord>()
            .WithMany()
            .HasForeignKey(booking => booking.ResourceId)
            .HasConstraintName("fk_bookings_resource")
            .OnDelete(DeleteBehavior.Restrict);
        HasUser(builder, nameof(BookingRecord.ForUserId), "fk_bookings_for_user");
        HasUser(builder, nameof(BookingRecord.MadeByUserId), "fk_bookings_made_by_user");
        HasUser(builder, nameof(BookingRecord.CancelledByUserId), "fk_bookings_cancelled_by_user");
        HasUser(builder, nameof(BookingRecord.DecidedByUserId), "fk_bookings_decided_by_user");
        builder.HasIndex(booking => new { booking.ForUserId, booking.StartsAt }).HasDatabaseName("ix_bookings_for_user_starts_at");
        builder.HasIndex(booking => new { booking.ResourceId, booking.StartsAt }).HasDatabaseName("ix_bookings_resource_starts_at");
    }

    private static void HasUser(EntityTypeBuilder<BookingRecord> builder, string keyProperty, string constraintName) =>
        builder.HasOne<UserRecord>()
            .WithMany()
            .HasForeignKey(keyProperty)
            .HasConstraintName(constraintName)
            .OnDelete(DeleteBehavior.Restrict);
}
