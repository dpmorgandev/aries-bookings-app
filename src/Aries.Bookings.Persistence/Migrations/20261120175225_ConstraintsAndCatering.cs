using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aries.Bookings.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConstraintsAndCatering : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "catering_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    name_key = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    is_retired = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catering_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "constraints",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_type_code = table.Column<string>(type: "text", nullable: true),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kind = table.Column<string>(type: "text", nullable: false),
                    minutes = table.Column<int>(type: "integer", nullable: true),
                    days = table.Column<int>(type: "integer", nullable: true),
                    count = table.Column<int>(type: "integer", nullable: true),
                    window_days = table.Column<int[]>(type: "integer[]", nullable: true),
                    window_opens = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    window_closes = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    allowed_roles = table.Column<string[]>(type: "text[]", nullable: true),
                    required_flag = table.Column<string>(type: "text", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_constraints", x => x.id);
                    table.CheckConstraint("ck_constraints_kind", "kind IN ('MaxDuration', 'MinNotice', 'Horizon', 'AvailabilityWindow', 'WhoMayBook', 'Buffer', 'Quota', 'RequiresApproval')");
                    table.CheckConstraint("ck_constraints_scope", "(resource_type_code IS NULL) <> (resource_id IS NULL)");
                    table.CheckConstraint("ck_constraints_values", "(kind IN ('MaxDuration', 'MinNotice', 'Buffer') AND minutes > 0)\nOR (kind = 'Horizon' AND days > 0)\nOR (kind = 'Quota' AND count > 0)\nOR (kind = 'AvailabilityWindow' AND window_days IS NOT NULL AND cardinality(window_days) > 0\n    AND window_opens IS NOT NULL AND window_closes IS NOT NULL)\nOR (kind = 'WhoMayBook' AND (allowed_roles IS NOT NULL OR required_flag IS NOT NULL))\nOR kind = 'RequiresApproval'");
                    table.ForeignKey(
                        name: "fk_constraints_resource",
                        column: x => x.resource_id,
                        principalTable: "resources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_constraints_type",
                        column: x => x.resource_type_code,
                        principalTable: "resource_types",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "catering_orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    booking_id = table.Column<Guid>(type: "uuid", nullable: false),
                    catering_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    headcount = table.Column<int>(type: "integer", nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    cancelled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catering_orders", x => x.id);
                    table.CheckConstraint("ck_catering_orders_headcount", "headcount > 0");
                    table.CheckConstraint("ck_catering_orders_status", "status IN ('Active', 'Cancelled')");
                    table.ForeignKey(
                        name: "fk_catering_orders_booking",
                        column: x => x.booking_id,
                        principalTable: "bookings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_catering_orders_item",
                        column: x => x.catering_item_id,
                        principalTable: "catering_items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ux_catering_items_name_key",
                table: "catering_items",
                column: "name_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_catering_orders_booking_id",
                table: "catering_orders",
                column: "booking_id");

            migrationBuilder.CreateIndex(
                name: "ix_catering_orders_catering_item_id",
                table: "catering_orders",
                column: "catering_item_id");

            migrationBuilder.CreateIndex(
                name: "ux_constraints_resource_kind",
                table: "constraints",
                columns: new[] { "resource_id", "kind" },
                unique: true,
                filter: "resource_type_code IS NULL");

            migrationBuilder.CreateIndex(
                name: "ux_constraints_type_kind",
                table: "constraints",
                columns: new[] { "resource_type_code", "kind" },
                unique: true,
                filter: "resource_id IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "catering_orders");

            migrationBuilder.DropTable(
                name: "constraints");

            migrationBuilder.DropTable(
                name: "catering_items");
        }
    }
}
