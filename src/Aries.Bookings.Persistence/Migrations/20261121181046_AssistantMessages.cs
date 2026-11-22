using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aries.Bookings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AssistantMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "assistant_messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    text = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_assistant_messages", x => x.id);
                    table.ForeignKey(
                        name: "fk_assistant_messages_user",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_audit_entries_assistant_message_id",
                table: "audit_entries",
                column: "assistant_message_id");

            migrationBuilder.CreateIndex(
                name: "ix_assistant_messages_created_at",
                table: "assistant_messages",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_assistant_messages_user_created_at",
                table: "assistant_messages",
                columns: new[] { "user_id", "created_at" });

            migrationBuilder.Sql(string.Join("\n",
                "INSERT INTO assistant_messages (id, user_id, conversation_id, text, created_at)",
                "SELECT DISTINCT ON (entry.assistant_message_id)",
                "       entry.assistant_message_id, entry.actor_user_id, entry.assistant_message_id,",
                "       '(this message was not recorded)', entry.occurred_at",
                "FROM audit_entries AS entry",
                "WHERE entry.assistant_message_id IS NOT NULL",
                "  AND entry.actor_user_id IS NOT NULL",
                "  AND NOT EXISTS (SELECT 1 FROM assistant_messages AS message WHERE message.id = entry.assistant_message_id)",
                "ORDER BY entry.assistant_message_id, entry.occurred_at;"));

            migrationBuilder.AddForeignKey(
                name: "fk_audit_entries_assistant_message",
                table: "audit_entries",
                column: "assistant_message_id",
                principalTable: "assistant_messages",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_audit_entries_assistant_message",
                table: "audit_entries");

            migrationBuilder.DropTable(
                name: "assistant_messages");

            migrationBuilder.DropIndex(
                name: "ix_audit_entries_assistant_message_id",
                table: "audit_entries");
        }
    }
}
