using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "inventory_adjustments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    adjustment_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    adjustment_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    adjustment_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    posted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_adjustments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_adjustment_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    adjustment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouse_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    unit_cost = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    line_total = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_adjustment_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_inventory_adjustment_lines_inventory_adjustments_adjustment",
                        column: x => x.adjustment_id,
                        principalTable: "inventory_adjustments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_adjustment_lines_adjustment_id",
                table: "inventory_adjustment_lines",
                column: "adjustment_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_adjustment_lines_tenant_id_company_id_adjustment_",
                table: "inventory_adjustment_lines",
                columns: new[] { "tenant_id", "company_id", "adjustment_id" });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_adjustment_lines_tenant_id_company_id_inventory_i",
                table: "inventory_adjustment_lines",
                columns: new[] { "tenant_id", "company_id", "inventory_item_id", "warehouse_id" });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_adjustments_tenant_id_company_id_adjustment_number",
                table: "inventory_adjustments",
                columns: new[] { "tenant_id", "company_id", "adjustment_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_inventory_adjustments_tenant_id_company_id_warehouse_id_adj",
                table: "inventory_adjustments",
                columns: new[] { "tenant_id", "company_id", "warehouse_id", "adjustment_date_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inventory_adjustment_lines");

            migrationBuilder.DropTable(
                name: "inventory_adjustments");
        }
    }
}
