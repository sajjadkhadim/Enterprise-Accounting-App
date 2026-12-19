using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierInvoiceMatchingAudits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "supplier_invoice_matching_audits",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    purchase_order_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    invoice_grand_total = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    purchase_order_total = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    total_amount_variance = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    is_fully_matched = table.Column<bool>(type: "boolean", nullable: false),
                    matched_line_count = table.Column<int>(type: "integer", nullable: false),
                    unmatched_line_count = table.Column<int>(type: "integer", nullable: false),
                    matched_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    matched_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_invoice_matching_audits", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "supplier_invoice_matching_audit_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    matching_audit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_invoice_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_order_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ordered_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    received_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    previously_invoiced_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    current_invoiced_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    remaining_receivable_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    purchase_order_unit_price = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    invoice_unit_price = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    quantity_variance = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    unit_price_variance = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    is_matched = table.Column<bool>(type: "boolean", nullable: false),
                    discrepancy = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_invoice_matching_audit_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_supplier_invoice_matching_audit_lines_supplier_invoice_matc",
                        column: x => x.matching_audit_id,
                        principalTable: "supplier_invoice_matching_audits",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_supplier_invoice_matching_audit_lines_matching_audit_id",
                table: "supplier_invoice_matching_audit_lines",
                column: "matching_audit_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_invoice_matching_audit_lines_tenant_id_company_id_",
                table: "supplier_invoice_matching_audit_lines",
                columns: new[] { "tenant_id", "company_id", "matching_audit_id", "supplier_invoice_line_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_invoice_matching_audits_tenant_id_company_id_suppl",
                table: "supplier_invoice_matching_audits",
                columns: new[] { "tenant_id", "company_id", "supplier_invoice_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "supplier_invoice_matching_audit_lines");

            migrationBuilder.DropTable(
                name: "supplier_invoice_matching_audits");
        }
    }
}
