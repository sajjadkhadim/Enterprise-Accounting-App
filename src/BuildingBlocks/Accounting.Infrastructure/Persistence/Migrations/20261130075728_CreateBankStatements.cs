using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateBankStatements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_cash_transaction_tenant_id_id",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_bank_transfer_tenant_id_id",
                table: "bank_transfers",
                columns: new[] { "tenant_id", "id" });

            migrationBuilder.CreateTable(
                name: "bank_statements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    statement_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    statement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    period_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    opening_balance = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    closing_balance = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    source_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_statements", x => x.id);
                    table.UniqueConstraint("ak_bank_statements_tenant_id_company_id_accounting_book_id_id", x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.id });
                    table.UniqueConstraint("ak_bank_statements_tenant_id_id", x => new { x.tenant_id, x.id });
                    table.CheckConstraint("ck_bank_statements_currency_code", "char_length(currency_code) = 3");
                    table.CheckConstraint("ck_bank_statements_period", "period_end_date >= period_start_date");
                    table.CheckConstraint("ck_bank_statements_statement_date", "statement_date >= period_start_date AND statement_date <= period_end_date");
                    table.ForeignKey(
                        name: "fk_bank_statements_bank_accounts_tenant_id_company_id_accounti",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.bank_account_id },
                        principalTable: "bank_accounts",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bank_statement_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    line_number = table.Column<int>(type: "integer", nullable: false),
                    transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    value_date = table.Column<DateOnly>(type: "date", nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    debit = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    credit = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    cash_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    bank_transfer_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_statement_lines", x => x.id);
                    table.CheckConstraint("ck_bank_statement_lines_amounts", "(debit > 0 AND credit = 0) OR (credit > 0 AND debit = 0)");
                    table.CheckConstraint("ck_bank_statement_lines_currency_code", "char_length(currency_code) = 3");
                    table.CheckConstraint("ck_bank_statement_lines_line_number", "line_number > 0");
                    table.ForeignKey(
                        name: "fk_bank_statement_lines_bank_statements_tenant_id_bank_stateme",
                        columns: x => new { x.tenant_id, x.bank_statement_id },
                        principalTable: "bank_statements",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_bank_statement_lines_bank_transfer_tenant_id_bank_transfer_",
                        columns: x => new { x.tenant_id, x.bank_transfer_id },
                        principalTable: "bank_transfers",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bank_statement_lines_cash_transaction_tenant_id_cash_transa",
                        columns: x => new { x.tenant_id, x.cash_transaction_id },
                        principalTable: "cash_transactions",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_lines_tenant_id_bank_statement_id_line_number",
                table: "bank_statement_lines",
                columns: new[] { "tenant_id", "bank_statement_id", "line_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_lines_tenant_id_bank_statement_id_status",
                table: "bank_statement_lines",
                columns: new[] { "tenant_id", "bank_statement_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_lines_tenant_id_bank_transfer_id",
                table: "bank_statement_lines",
                columns: new[] { "tenant_id", "bank_transfer_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_lines_tenant_id_cash_transaction_id",
                table: "bank_statement_lines",
                columns: new[] { "tenant_id", "cash_transaction_id" },
                unique: true,
                filter: "cash_transaction_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_bank_statements_tenant_id_bank_account_id_period_start_date",
                table: "bank_statements",
                columns: new[] { "tenant_id", "bank_account_id", "period_start_date", "period_end_date" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statements_tenant_id_company_id_accounting_book_id_ban",
                table: "bank_statements",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_account_id", "statement_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bank_statements_tenant_id_company_id_accounting_book_id_sta",
                table: "bank_statements",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "statement_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_statement_lines");

            migrationBuilder.DropTable(
                name: "bank_statements");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_cash_transaction_tenant_id_id",
                table: "cash_transactions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_bank_transfer_tenant_id_id",
                table: "bank_transfers");
        }
    }
}
