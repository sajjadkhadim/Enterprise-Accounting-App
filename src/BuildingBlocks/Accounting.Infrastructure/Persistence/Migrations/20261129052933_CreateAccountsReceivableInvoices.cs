using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAccountsReceivableInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customer_invoices",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    customer_reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    invoice_date = table.Column<DateOnly>(type: "date", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_invoices", x => x.id);
                    table.CheckConstraint("ck_customer_invoices_currency_code", "length(currency_code) = 3");
                    table.CheckConstraint("ck_customer_invoices_due_date", "due_date >= invoice_date");
                });

            migrationBuilder.CreateTable(
                name: "customer_invoice_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    tax_rate = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_invoice_lines", x => x.id);
                    table.CheckConstraint("ck_customer_invoice_lines_quantity", "quantity > 0");
                    table.CheckConstraint("ck_customer_invoice_lines_tax_rate", "tax_rate >= 0 AND tax_rate <= 100");
                    table.CheckConstraint("ck_customer_invoice_lines_unit_price", "unit_price > 0");
                    table.ForeignKey(
                        name: "fk_customer_invoice_lines_customer_invoices_customer_invoice_id",
                        column: x => x.customer_invoice_id,
                        principalTable: "customer_invoices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_customer_invoice_lines_account_id",
                table: "customer_invoice_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_invoice_lines_customer_invoice_id",
                table: "customer_invoice_lines",
                column: "customer_invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_invoices_tenant_id_company_id_customer_id_invoice_",
                table: "customer_invoices",
                columns: new[] { "tenant_id", "company_id", "customer_id", "invoice_date" });

            migrationBuilder.CreateIndex(
                name: "ix_customer_invoices_tenant_id_company_id_invoice_number",
                table: "customer_invoices",
                columns: new[] { "tenant_id", "company_id", "invoice_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_customer_invoices_tenant_id_company_id_status_due_date",
                table: "customer_invoices",
                columns: new[] { "tenant_id", "company_id", "status", "due_date" });

            migrationBuilder.CreateIndex(
                name: "ix_customer_invoices_tenant_id_journal_entry_id",
                table: "customer_invoices",
                columns: new[] { "tenant_id", "journal_entry_id" },
                unique: true,
                filter: "journal_entry_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "customer_invoice_lines");

            migrationBuilder.DropTable(
                name: "customer_invoices");
        }
    }
}
