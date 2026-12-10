using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetMaintenanceVendorInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_vendor_invoices",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vendor_id = table.Column<Guid>(type: "uuid", nullable: false),
                    work_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    invoice_date = table.Column<DateOnly>(type: "date", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_vendor_invoices", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_maintenance_vendor_invoices_fixed_asset_mainten",
                        column: x => x.vendor_id,
                        principalTable: "fixed_asset_maintenance_vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_fixed_asset_maintenance_vendor_invoices_fixed_asset_mainten1",
                        column: x => x.work_order_id,
                        principalTable: "fixed_asset_maintenance_work_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i",
                table: "fixed_asset_maintenance_vendor_invoices",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "invoice_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i1",
                table: "fixed_asset_maintenance_vendor_invoices",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "work_order_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i2",
                table: "fixed_asset_maintenance_vendor_invoices",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "vendor_id", "invoice_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_vendor_id",
                table: "fixed_asset_maintenance_vendor_invoices",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_work_order_id",
                table: "fixed_asset_maintenance_vendor_invoices",
                column: "work_order_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_vendor_invoices");
        }
    }
}
