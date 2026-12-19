using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseReturns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "purchase_return_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_return_id = table.Column<Guid>(type: "uuid", nullable: false),
                    goods_receipt_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouse_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    return_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    unit_cost = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_return_lines", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_purchase_return_lines_tenant_id_company_id_goods_receipt_li",
                table: "purchase_return_lines",
                columns: new[] { "tenant_id", "company_id", "goods_receipt_line_id" });

            migrationBuilder.CreateIndex(
                name: "ix_purchase_return_lines_tenant_id_company_id_inventory_item_i",
                table: "purchase_return_lines",
                columns: new[] { "tenant_id", "company_id", "inventory_item_id", "warehouse_id" });

            migrationBuilder.CreateIndex(
                name: "ix_purchase_return_lines_tenant_id_company_id_purchase_return_",
                table: "purchase_return_lines",
                columns: new[] { "tenant_id", "company_id", "purchase_return_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "purchase_return_lines");
        }
    }
}
