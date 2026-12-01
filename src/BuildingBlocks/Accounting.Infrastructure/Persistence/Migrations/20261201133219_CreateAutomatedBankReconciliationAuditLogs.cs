using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAutomatedBankReconciliationAuditLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "automated_bank_reconciliation_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidate_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    candidate_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    confidence_score = table.Column<int>(type: "integer", nullable: false),
                    action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_automated_bank_reconciliation_audit_logs", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_automated_reconciliation_audit_line",
                table: "automated_bank_reconciliation_audit_logs",
                columns: new[] { "tenant_id", "company_id", "bank_statement_line_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_automated_reconciliation_audit_statement",
                table: "automated_bank_reconciliation_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_statement_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "automated_bank_reconciliation_audit_logs");
        }
    }
}
