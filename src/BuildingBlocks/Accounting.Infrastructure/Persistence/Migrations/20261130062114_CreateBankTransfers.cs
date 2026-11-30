using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateBankTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bank_transfers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    destination_bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transfer_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    transfer_date = table.Column<DateOnly>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reversal_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_transfers", x => x.id);
                    table.CheckConstraint("ck_bank_transfers_amount_positive", "amount > 0");
                    table.CheckConstraint("ck_bank_transfers_currency_code_length", "char_length(currency_code) = 3");
                    table.CheckConstraint("ck_bank_transfers_different_accounts", "source_bank_account_id <> destination_bank_account_id");
                    table.ForeignKey(
                        name: "fk_bank_transfers_bank_accounts_tenant_id_company_id_accountin",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.destination_bank_account_id },
                        principalTable: "bank_accounts",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bank_transfers_bank_accounts_tenant_id_company_id_accountin1",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.source_bank_account_id },
                        principalTable: "bank_accounts",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bank_transfers_journal_entries_tenant_id_company_id_account",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.journal_entry_id },
                        principalTable: "journal_entries",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bank_transfers_journal_entries_tenant_id_company_id_account1",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.reversal_journal_entry_id },
                        principalTable: "journal_entries",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_company_id_accounting_book_id_dest",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "destination_bank_account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_company_id_accounting_book_id_jour",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "journal_entry_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_company_id_accounting_book_id_reve",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "reversal_journal_entry_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_company_id_accounting_book_id_sour",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "source_bank_account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_company_id_accounting_book_id_tran",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "transfer_date" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_company_id_accounting_book_id_tran1",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "transfer_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_destination_bank_account_id_transf",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "destination_bank_account_id", "transfer_date" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_journal_entry_id",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "journal_entry_id" },
                unique: true,
                filter: "journal_entry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_reversal_journal_entry_id",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "reversal_journal_entry_id" },
                unique: true,
                filter: "reversal_journal_entry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_bank_transfers_tenant_id_source_bank_account_id_transfer_da",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "source_bank_account_id", "transfer_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_transfers");
        }
    }
}
