using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetMaintenanceVendorInvoicePayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i2",
                table: "fixed_asset_maintenance_vendor_invoices",
                newName: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i3");

            migrationBuilder.AddColumn<int>(
                name: "approval_status",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "approved_at_utc",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "approved_by_user_id",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "rejected_at_utc",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "rejected_by_user_id",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rejection_reason",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "submitted_at_utc",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "submitted_by_user_id",
                table: "fixed_asset_maintenance_vendor_invoices",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_vendor_invoice_approval_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    action_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    comments = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_vendor_invoice_approval_history", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_maintenance_vendor_invoice_approval_history_fix",
                        column: x => x.invoice_id,
                        principalTable: "fixed_asset_maintenance_vendor_invoices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_vendor_invoice_payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    payment_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_vendor_invoice_payments", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_maintenance_vendor_invoice_payments_fixed_asset",
                        column: x => x.invoice_id,
                        principalTable: "fixed_asset_maintenance_vendor_invoices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i2",
                table: "fixed_asset_maintenance_vendor_invoices",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "approval_status", "invoice_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoice_approval_history_inv",
                table: "fixed_asset_maintenance_vendor_invoice_approval_history",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoice_approval_history_ten",
                table: "fixed_asset_maintenance_vendor_invoice_approval_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "invoice_id", "action_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoice_payments_invoice_id",
                table: "fixed_asset_maintenance_vendor_invoice_payments",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoice_payments_tenant_id_c",
                table: "fixed_asset_maintenance_vendor_invoice_payments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "payment_reference" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoice_payments_tenant_id_c1",
                table: "fixed_asset_maintenance_vendor_invoice_payments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "invoice_id", "payment_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_vendor_invoice_approval_history");

            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_vendor_invoice_payments");

            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i2",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "approval_status",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "approved_at_utc",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "approved_by_user_id",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "rejected_at_utc",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "rejected_by_user_id",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "rejection_reason",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "submitted_at_utc",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.DropColumn(
                name: "submitted_by_user_id",
                table: "fixed_asset_maintenance_vendor_invoices");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i3",
                table: "fixed_asset_maintenance_vendor_invoices",
                newName: "ix_fixed_asset_maintenance_vendor_invoices_tenant_id_company_i2");
        }
    }
}
