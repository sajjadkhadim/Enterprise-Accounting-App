using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryStockTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "inventory_stock_transfers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transfer_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    source_warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    destination_warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transfer_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    posted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_stock_transfers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_stock_transfer_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    stock_transfer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    destination_warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_warehouse_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    destination_warehouse_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transfer_quantity = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    unit_cost = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    line_total = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_stock_transfer_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_inventory_stock_transfer_lines_inventory_stock_transfers_st",
                        column: x => x.stock_transfer_id,
                        principalTable: "inventory_stock_transfers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_transfer_lines_stock_transfer_id",
                table: "inventory_stock_transfer_lines",
                column: "stock_transfer_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_transfer_lines_tenant_id_company_id_invento",
                table: "inventory_stock_transfer_lines",
                columns: new[] { "tenant_id", "company_id", "inventory_item_id", "source_warehouse_id", "destination_warehouse_id" });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_transfer_lines_tenant_id_company_id_stock_t",
                table: "inventory_stock_transfer_lines",
                columns: new[] { "tenant_id", "company_id", "stock_transfer_id" });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_transfers_tenant_id_company_id_source_wareh",
                table: "inventory_stock_transfers",
                columns: new[] { "tenant_id", "company_id", "source_warehouse_id", "transfer_date_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_stock_transfers_tenant_id_company_id_transfer_num",
                table: "inventory_stock_transfers",
                columns: new[] { "tenant_id", "company_id", "transfer_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inventory_stock_transfer_lines");

            migrationBuilder.DropTable(
                name: "inventory_stock_transfers");
        }
    }
}
