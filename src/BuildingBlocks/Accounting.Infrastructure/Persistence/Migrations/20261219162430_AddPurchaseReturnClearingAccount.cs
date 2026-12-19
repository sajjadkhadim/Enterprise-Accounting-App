using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseReturnClearingAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "purchase_return_clearing_account_id",
                table: "inventory_gl_account_mappings",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "supplier_id",
                table: "goods_receipts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "ix_goods_receipts_tenant_id_company_id_supplier_id_receipt_dat",
                table: "goods_receipts",
                columns: new[] { "tenant_id", "company_id", "supplier_id", "receipt_date_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_goods_receipts_tenant_id_company_id_supplier_id_receipt_dat",
                table: "goods_receipts");

            migrationBuilder.DropColumn(
                name: "purchase_return_clearing_account_id",
                table: "inventory_gl_account_mappings");

            migrationBuilder.DropColumn(
                name: "supplier_id",
                table: "goods_receipts");
        }
    }
}
