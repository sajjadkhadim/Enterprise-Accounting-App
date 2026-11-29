using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAccountsReceivableCustomerReceipts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customer_receipts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receipt_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    receipt_date = table.Column<DateOnly>(type: "date", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receipt_method = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reversal_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reversed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_receipts", x => x.id);
                    table.CheckConstraint("ck_customer_receipts_currency_code", "char_length(currency_code) = 3");
                });

            migrationBuilder.CreateTable(
                name: "customer_receipt_allocations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_receipt_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_receipt_allocations", x => x.id);
                    table.CheckConstraint("ck_customer_receipt_allocations_amount", "amount > 0");
                    table.ForeignKey(
                        name: "fk_customer_receipt_allocations_customer_receipt_customer_rece",
                        column: x => x.customer_receipt_id,
                        principalTable: "customer_receipts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_customer_receipt_allocations_customer_invoice_id",
                table: "customer_receipt_allocations",
                column: "customer_invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_receipt_allocations_customer_receipt_id_customer_i",
                table: "customer_receipt_allocations",
                columns: new[] { "customer_receipt_id", "customer_invoice_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_customer_receipts_tenant_id_company_id_customer_id_receipt_",
                table: "customer_receipts",
                columns: new[] { "tenant_id", "company_id", "customer_id", "receipt_date" });

            migrationBuilder.CreateIndex(
                name: "ix_customer_receipts_tenant_id_company_id_receipt_number",
                table: "customer_receipts",
                columns: new[] { "tenant_id", "company_id", "receipt_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_customer_receipts_tenant_id_company_id_status_receipt_date",
                table: "customer_receipts",
                columns: new[] { "tenant_id", "company_id", "status", "receipt_date" });

            migrationBuilder.CreateIndex(
                name: "ix_customer_receipts_tenant_id_journal_entry_id",
                table: "customer_receipts",
                columns: new[] { "tenant_id", "journal_entry_id" },
                unique: true,
                filter: "journal_entry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_customer_receipts_tenant_id_reversal_journal_entry_id",
                table: "customer_receipts",
                columns: new[] { "tenant_id", "reversal_journal_entry_id" },
                unique: true,
                filter: "reversal_journal_entry_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "customer_receipt_allocations");

            migrationBuilder.DropTable(
                name: "customer_receipts");
        }
    }
}
