using Aries.Bookings.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aries.Bookings.Persistence.Configurations;

internal sealed class AssistantMessageRecordConfiguration : IEntityTypeConfiguration<AssistantMessageRecord>
{
    public void Configure(EntityTypeBuilder<AssistantMessageRecord> builder)
    {
        builder.ToTable("assistant_messages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Text).IsRequired();
        builder.HasOne<UserRecord>()
            .WithMany()
            .HasForeignKey(message => message.UserId)
            .HasConstraintName("fk_assistant_messages_user")
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(message => new { message.UserId, message.CreatedAt }).HasDatabaseName("ix_assistant_messages_user_created_at");
        builder.HasIndex(message => message.CreatedAt).HasDatabaseName("ix_assistant_messages_created_at");
    }
}
