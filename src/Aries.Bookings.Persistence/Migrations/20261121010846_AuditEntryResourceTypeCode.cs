using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aries.Bookings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AuditEntryResourceTypeCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "resource_type_code",
                table: "audit_entries",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "resource_type_code",
                table: "audit_entries");
        }
    }
}
