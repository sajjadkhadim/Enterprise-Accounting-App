using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateBankReconciliationAuditLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "ak_bank_statements_tenant_id_company_id_accounting_book_id_id",
                table: "bank_statements");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_bank_statement_tenant_id_company_id_accounting_book_id_id",
                table: "bank_statements",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" });

            migrationBuilder.CreateTable(
                name: "bank_reconciliation_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    statement_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    action = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    previous_status = table.Column<int>(type: "integer", nullable: false),
                    new_status = table.Column<int>(type: "integer", nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    opening_balance = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    statement_closing_balance = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    calculated_closing_balance = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    difference = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    balance_difference_confirmed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_reconciliation_audit_logs", x => x.id);
                    table.CheckConstraint("ck_bank_reconciliation_audit_logs_action", "char_length(action) > 0");
                    table.CheckConstraint("ck_bank_reconciliation_audit_logs_status", "previous_status > 0 AND new_status > 0");
                    table.ForeignKey(
                        name: "fk_bank_reconciliation_audit_logs_bank_statement_tenant_id_com",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.bank_statement_id },
                        principalTable: "bank_statements",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bank_reconciliation_audit_logs_tenant_id_bank_statement_id_",
                table: "bank_reconciliation_audit_logs",
                columns: new[] { "tenant_id", "bank_statement_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_reconciliation_audit_logs_tenant_id_company_id_account",
                table: "bank_reconciliation_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_statement_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_reconciliation_audit_logs_tenant_id_company_id_perform",
                table: "bank_reconciliation_audit_logs",
                columns: new[] { "tenant_id", "company_id", "performed_by_user_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_reconciliation_audit_logs");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_bank_statement_tenant_id_company_id_accounting_book_id_id",
                table: "bank_statements");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_bank_statements_tenant_id_company_id_accounting_book_id_id",
                table: "bank_statements",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" });
        }
    }
}
