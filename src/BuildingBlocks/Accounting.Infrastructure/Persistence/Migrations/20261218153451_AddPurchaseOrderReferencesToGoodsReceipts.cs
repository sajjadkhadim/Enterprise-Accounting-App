using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseOrderReferencesToGoodsReceipts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "purchase_order_id",
                table: "goods_receipts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "purchase_order_line_id",
                table: "goods_receipt_lines",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_goods_receipts_tenant_id_company_id_purchase_order_id",
                table: "goods_receipts",
                columns: new[] { "tenant_id", "company_id", "purchase_order_id" });

            migrationBuilder.CreateIndex(
                name: "ix_goods_receipt_lines_tenant_id_company_id_purchase_order_lin",
                table: "goods_receipt_lines",
                columns: new[] { "tenant_id", "company_id", "purchase_order_line_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_goods_receipts_tenant_id_company_id_purchase_order_id",
                table: "goods_receipts");

            migrationBuilder.DropIndex(
                name: "ix_goods_receipt_lines_tenant_id_company_id_purchase_order_lin",
                table: "goods_receipt_lines");

            migrationBuilder.DropColumn(
                name: "purchase_order_id",
                table: "goods_receipts");

            migrationBuilder.DropColumn(
                name: "purchase_order_line_id",
                table: "goods_receipt_lines");
        }
    }
}
