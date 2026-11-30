using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateCashManagementBankAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bank_accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    general_ledger_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    bank_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    bank_branch = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    account_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    iban = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    swift_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    currency_code = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    account_type = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    opening_date = table.Column<DateOnly>(type: "date", nullable: true),
                    opening_balance = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_accounts", x => x.id);
                    table.CheckConstraint("ck_bank_accounts_currency_code", "char_length(currency_code) = 3");
                    table.CheckConstraint("ck_bank_accounts_opening_balance", "opening_balance >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "ix_bank_accounts_tenant_id_accounting_book_id",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "accounting_book_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_accounts_tenant_id_company_id",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "company_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_accounts_tenant_id_company_id_accounting_book_id_accou",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "account_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bank_accounts_tenant_id_company_id_accounting_book_id_status",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_accounts_tenant_id_general_ledger_account_id",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "general_ledger_account_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_accounts");
        }
    }
}
