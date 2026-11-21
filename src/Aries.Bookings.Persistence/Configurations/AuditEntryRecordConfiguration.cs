using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

internal sealed class AuditEntryRecordConfiguration : IEntityTypeConfiguration<AuditEntryRecord>
{
    public void Configure(EntityTypeBuilder<AuditEntryRecord> builder)
    {
        builder.ToTable(
            "audit_entries",
            table => table.HasCheckConstraint("ck_audit_entries_channel", "channel IN ('Ui', 'Api', 'Assistant', 'System')"));
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id).UseIdentityByDefaultColumn();
        builder.Property(entry => entry.OccurredAt).IsRequired();
        builder.Property(entry => entry.Channel).IsRequired();
        builder.Property(entry => entry.Action).IsRequired();
        builder.Property(entry => entry.EntityType).IsRequired();
        builder.Property(entry => entry.Changes).HasColumnType("jsonb").IsRequired();
        builder.HasOne<UserRecord>()
            .WithMany()
            .HasForeignKey(entry => entry.ActorUserId)
            .HasConstraintName("fk_audit_entries_actor")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<UserRecord>()
            .WithMany()
            .HasForeignKey(entry => entry.OnBehalfOfUserId)
            .HasConstraintName("fk_audit_entries_on_behalf_of")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AssistantMessageRecord>()
            .WithMany()
            .HasForeignKey(entry => entry.AssistantMessageId)
            .HasConstraintName("fk_audit_entries_assistant_message")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(entry => entry.OccurredAt).IsDescending(true).HasDatabaseName("ix_audit_entries_occurred_at");
        builder.HasIndex(entry => new { entry.ActorUserId, entry.OccurredAt })
            .IsDescending(false, true)
            .HasDatabaseName("ix_audit_entries_actor_occurred_at");
        builder.HasIndex(entry => new { entry.EntityType, entry.EntityId, entry.OccurredAt })
            .IsDescending(false, false, true)
            .HasDatabaseName("ix_audit_entries_entity_occurred_at");
        builder.HasIndex(entry => new { entry.ResourceId, entry.OccurredAt })
            .IsDescending(false, true)
            .HasDatabaseName("ix_audit_entries_resource_occurred_at");
    }
}
