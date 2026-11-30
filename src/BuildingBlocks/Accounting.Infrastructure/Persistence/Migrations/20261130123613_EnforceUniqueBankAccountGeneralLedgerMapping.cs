using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnforceUniqueBankAccountGeneralLedgerMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_bank_accounts_tenant_id_company_id_accounting_book_id_gener",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "general_ledger_account_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_bank_accounts_tenant_id_company_id_accounting_book_id_gener",
                table: "bank_accounts");
        }
    }
}
