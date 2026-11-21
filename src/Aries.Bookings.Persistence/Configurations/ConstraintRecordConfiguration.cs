using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

/// <summary><c>constraints</c> (data-model C3, C6): one row per (scope, kind), each kind holding the value columns it needs.</summary>
internal sealed class ConstraintRecordConfiguration : IEntityTypeConfiguration<ConstraintRecord>
{
    public void Configure(EntityTypeBuilder<ConstraintRecord> builder)
    {
        builder.ToTable("constraints", table =>
        {
            table.HasCheckConstraint("ck_constraints_scope", "(resource_type_code IS NULL) <> (resource_id IS NULL)");
            table.HasCheckConstraint(
                "ck_constraints_kind",
                "kind IN ('MaxDuration', 'MinNotice', 'Horizon', 'AvailabilityWindow', 'WhoMayBook', 'Buffer', 'Quota', 'RequiresApproval')");
            table.HasCheckConstraint(
                "ck_constraints_values",
                """
                (kind IN ('MaxDuration', 'MinNotice', 'Buffer') AND minutes > 0)
                OR (kind = 'Horizon' AND days > 0)
                OR (kind = 'Quota' AND count > 0)
                OR (kind = 'AvailabilityWindow' AND window_days IS NOT NULL AND cardinality(window_days) > 0
                    AND window_opens IS NOT NULL AND window_closes IS NOT NULL)
                OR (kind = 'WhoMayBook' AND (allowed_roles IS NOT NULL OR required_flag IS NOT NULL))
                OR kind = 'RequiresApproval'
                """.ReplaceLineEndings("\n")); // a raw string takes the source file's line endings; the model and snapshot must not
        });
        builder.HasKey(constraint => constraint.Id);
        builder.Property(constraint => constraint.Kind).IsRequired();
        builder.Property(constraint => constraint.UpdatedAt).IsRequired();
        builder.HasOne<ResourceTypeRecord>()
            .WithMany()
            .HasForeignKey(constraint => constraint.ResourceTypeCode)
            .HasConstraintName("fk_constraints_type")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ResourceRecord>()
            .WithMany()
            .HasForeignKey(constraint => constraint.ResourceId)
            .HasConstraintName("fk_constraints_resource")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(constraint => new { constraint.ResourceTypeCode, constraint.Kind })
            .IsUnique()
            .HasFilter("resource_id IS NULL")
            .HasDatabaseName("ux_constraints_type_kind");
        builder.HasIndex(constraint => new { constraint.ResourceId, constraint.Kind })
            .IsUnique()
            .HasFilter("resource_type_code IS NULL")
            .HasDatabaseName("ux_constraints_resource_kind");
    }
}
