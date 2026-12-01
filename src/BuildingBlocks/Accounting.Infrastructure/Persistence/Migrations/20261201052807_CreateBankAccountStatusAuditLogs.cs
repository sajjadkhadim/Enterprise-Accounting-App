using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateBankAccountStatusAuditLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bank_account_status_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    previous_status = table.Column<int>(type: "integer", nullable: false),
                    new_status = table.Column<int>(type: "integer", nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    comments = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_account_status_audit_logs", x => x.id);
                    table.CheckConstraint("ck_bank_account_status_audit_new_status", "new_status > 0");
                    table.CheckConstraint("ck_bank_account_status_audit_previous_status", "previous_status > 0");
                    table.ForeignKey(
                        name: "fk_bank_account_status_audit_logs_bank_accounts_tenant_id_comp",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.bank_account_id },
                        principalTable: "bank_accounts",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bank_account_status_audit_logs_tenant_id_company_id_account",
                table: "bank_account_status_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_account_status_audit_logs_tenant_id_company_id_bank_ac",
                table: "bank_account_status_audit_logs",
                columns: new[] { "tenant_id", "company_id", "bank_account_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_account_status_audit_logs_tenant_id_company_id_perform",
                table: "bank_account_status_audit_logs",
                columns: new[] { "tenant_id", "company_id", "performed_by_user_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_account_status_audit_logs");
        }
    }
}
