using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateMaintenanceVendorInvoiceEmailHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_vendor_invoice_email_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recipient_email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    subject = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    sent_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sent_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_successful = table.Column<bool>(type: "boolean", nullable: false),
                    error_message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_vendor_invoice_email_history", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_maintenance_vendor_invoice_email_history_fixed_",
                        column: x => x.invoice_id,
                        principalTable: "fixed_asset_maintenance_vendor_invoices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoice_email_history_invoic",
                table: "fixed_asset_maintenance_vendor_invoice_email_history",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendor_invoice_email_history_tenant",
                table: "fixed_asset_maintenance_vendor_invoice_email_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "invoice_id", "sent_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_vendor_invoice_email_history");
        }
    }
}
