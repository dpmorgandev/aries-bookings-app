using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aries.Bookings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Bookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bookings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    occupied_until = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    buffer_minutes = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    status = table.Column<string>(type: "text", nullable: false),
                    for_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    made_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attendees = table.Column<int>(type: "integer", nullable: true),
                    seats_at_booking = table.Column<int>(type: "integer", nullable: true),
                    title = table.Column<string>(type: "text", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    cancelled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    cancelled_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cancellation_reason = table.Column<string>(type: "text", nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    decided_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    checked_in_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bookings", x => x.id);
                    table.CheckConstraint("ck_bookings_block", "kind <> 'Block' OR (for_user_id IS NULL AND attendees IS NULL AND reason IS NOT NULL)");
                    table.CheckConstraint("ck_bookings_booking", "kind <> 'Booking' OR for_user_id IS NOT NULL");
                    table.CheckConstraint("ck_bookings_kind", "kind IN ('Booking', 'Block')");
                    table.CheckConstraint("ck_bookings_status", "status IN ('Pending', 'Confirmed', 'Cancelled', 'Rejected', 'Released')");
                    table.ForeignKey(
                        name: "fk_bookings_cancelled_by_user",
                        column: x => x.cancelled_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bookings_decided_by_user",
                        column: x => x.decided_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bookings_for_user",
                        column: x => x.for_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bookings_made_by_user",
                        column: x => x.made_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bookings_resource",
                        column: x => x.resource_id,
                        principalTable: "resources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bookings_cancelled_by_user_id",
                table: "bookings",
                column: "cancelled_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_bookings_decided_by_user_id",
                table: "bookings",
                column: "decided_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_bookings_for_user_starts_at",
                table: "bookings",
                columns: new[] { "for_user_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_bookings_made_by_user_id",
                table: "bookings",
                column: "made_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_bookings_resource_starts_at",
                table: "bookings",
                columns: new[] { "resource_id", "starts_at" });

            // BOOK-1 in the database (data-model C4): EF can't model an exclusion constraint. Half-open '[)' ranges, active rows only.
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");
            migrationBuilder.Sql(
                """
                ALTER TABLE bookings ADD CONSTRAINT ex_bookings_no_overlap
                  EXCLUDE USING gist (
                    resource_id WITH =,
                    tstzrange(starts_at, occupied_until, '[)') WITH &&
                  )
                  WHERE (status IN ('Pending', 'Confirmed'));
                """);
            migrationBuilder.Sql(
                "ALTER TABLE bookings ADD CONSTRAINT ck_bookings_interval CHECK (ends_at > starts_at AND occupied_until >= ends_at);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Dropping the table drops both constraints; btree_gist stays, as other tables may come to use it.
            migrationBuilder.DropTable(
                name: "bookings");
        }
    }
}
