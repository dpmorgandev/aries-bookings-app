using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

internal sealed class IdempotencyKeyRecordConfiguration : IEntityTypeConfiguration<IdempotencyKeyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyKeyRecord> builder)
    {
        builder.ToTable(
            "idempotency_keys",
            table =>
            {
                table.HasCheckConstraint("ck_idempotency_keys_key_length", "char_length(key) BETWEEN 1 AND 64");
                table.HasCheckConstraint("ck_idempotency_keys_expiry", "expires_at > created_at");
            });
        builder.HasKey(key => new { key.UserId, key.Key });
        builder.Property(key => key.Key).IsRequired();
        builder.Property(key => key.Method).IsRequired();
        builder.Property(key => key.Route).IsRequired();
        builder.Property(key => key.RequestHash).IsRequired();
        builder.HasOne<UserRecord>()
            .WithMany()
            .HasForeignKey(key => key.UserId)
            .HasConstraintName("fk_idempotency_keys_user")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(key => key.ExpiresAt).HasDatabaseName("ix_idempotency_keys_expires_at");
    }
}
