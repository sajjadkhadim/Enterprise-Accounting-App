using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateCashManagementTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.DropIndex(
            //     name: "ix_journal_entries_tenant_id_company_id_accounting_book_id",
            //     table: "journal_entries");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_journal_entries_tenant_id_company_id_accounting_book_id_id",
                table: "journal_entries",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_journal_entries_tenant_id_id",
                table: "journal_entries",
                columns: new[] { "tenant_id", "id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_bank_accounts_tenant_id_company_id_accounting_book_id_id",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" });

            migrationBuilder.CreateTable(
                name: "cash_transactions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    counter_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    transaction_type = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reversal_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cash_transactions", x => x.id);
                    table.CheckConstraint("ck_cash_transactions_amount", "amount > 0");
                    table.CheckConstraint("ck_cash_transactions_currency_code", "char_length(currency_code) = 3");
                    table.ForeignKey(
                        name: "fk_cash_transactions_accounting_books_tenant_id_company_id_acc",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id },
                        principalTable: "accounting_books",
                        principalColumns: new[] { "tenant_id", "company_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cash_transactions_accounts_tenant_id_counter_account_id",
                        columns: x => new { x.tenant_id, x.counter_account_id },
                        principalTable: "accounts",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cash_transactions_bank_accounts_tenant_id_company_id_accoun",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.bank_account_id },
                        principalTable: "bank_accounts",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cash_transactions_companies_tenant_id_company_id",
                        columns: x => new { x.tenant_id, x.company_id },
                        principalTable: "companies",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cash_transactions_journal_entries_tenant_id_company_id_acco",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.journal_entry_id },
                        principalTable: "journal_entries",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cash_transactions_journal_entries_tenant_id_company_id_acco1",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.reversal_journal_entry_id },
                        principalTable: "journal_entries",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_bank_account_id_transaction_date",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "bank_account_id", "transaction_date" });

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_company_id_accounting_book_id_b",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_company_id_accounting_book_id_j",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "journal_entry_id" });

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_company_id_accounting_book_id_r",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "reversal_journal_entry_id" });

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_company_id_accounting_book_id_t",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "transaction_date" });

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_company_id_accounting_book_id_t1",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "transaction_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_counter_account_id",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "counter_account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_journal_entry_id",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "journal_entry_id" },
                unique: true,
                filter: "journal_entry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_reversal_journal_entry_id",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "reversal_journal_entry_id" },
                unique: true,
                filter: "reversal_journal_entry_id IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "fk_bank_accounts_accounting_books_tenant_id_company_id_account",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                principalTable: "accounting_books",
                principalColumns: new[] { "tenant_id", "company_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bank_accounts_accounts_tenant_id_general_ledger_account_id",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "general_ledger_account_id" },
                principalTable: "accounts",
                principalColumns: new[] { "tenant_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bank_accounts_companies_tenant_id_company_id",
                table: "bank_accounts",
                columns: new[] { "tenant_id", "company_id" },
                principalTable: "companies",
                principalColumns: new[] { "tenant_id", "id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bank_accounts_accounting_books_tenant_id_company_id_account",
                table: "bank_accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_bank_accounts_accounts_tenant_id_general_ledger_account_id",
                table: "bank_accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_bank_accounts_companies_tenant_id_company_id",
                table: "bank_accounts");

            migrationBuilder.DropTable(
                name: "cash_transactions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_journal_entries_tenant_id_company_id_accounting_book_id_id",
                table: "journal_entries");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_journal_entries_tenant_id_id",
                table: "journal_entries");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_bank_accounts_tenant_id_company_id_accounting_book_id_id",
                table: "bank_accounts");

            // migrationBuilder.CreateIndex(
            //     name: "ix_journal_entries_tenant_id_company_id_accounting_book_id",
            //     table: "journal_entries",
            //     columns: new[] { "tenant_id", "company_id", "accounting_book_id" });
        }
    }
}
