using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateSupplierPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "supplier_payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    payment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_method = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_payments", x => x.id);
                    table.CheckConstraint("ck_supplier_payments_currency_code", "char_length(currency_code) = 3");
                    table.ForeignKey(
                        name: "fk_supplier_payments_accounts_bank_account_id",
                        column: x => x.bank_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "supplier_payment_allocations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    supplier_payment_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_payment_allocations", x => x.id);
                    table.CheckConstraint("ck_supplier_payment_allocations_amount", "amount > 0");
                    table.ForeignKey(
                        name: "fk_supplier_payment_allocations_supplier_bills_supplier_bill_id",
                        column: x => x.supplier_bill_id,
                        principalTable: "supplier_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_supplier_payment_allocations_supplier_payment_supplier_paym",
                        column: x => x.supplier_payment_id,
                        principalTable: "supplier_payments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_supplier_payment_allocations_supplier_bill_id",
                table: "supplier_payment_allocations",
                column: "supplier_bill_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_payment_allocations_supplier_payment_id_supplier_b",
                table: "supplier_payment_allocations",
                columns: new[] { "supplier_payment_id", "supplier_bill_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_payments_bank_account_id",
                table: "supplier_payments",
                column: "bank_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_payments_tenant_id_company_id_accounting_book_id_p",
                table: "supplier_payments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "payment_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_payments_tenant_id_company_id_supplier_id_payment_",
                table: "supplier_payments",
                columns: new[] { "tenant_id", "company_id", "supplier_id", "payment_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "supplier_payment_allocations");

            migrationBuilder.DropTable(
                name: "supplier_payments");
        }
    }
}
