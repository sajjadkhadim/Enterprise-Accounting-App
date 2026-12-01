using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateBankStatementExceptionAgingSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bank_statement_exception_aging_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warning_after_days = table.Column<int>(type: "integer", nullable: false),
                    critical_after_days = table.Column<int>(type: "integer", nullable: false),
                    overdue_after_days = table.Column<int>(type: "integer", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_statement_exception_aging_settings", x => x.id);
                    table.CheckConstraint("ck_bank_statement_exception_aging_settings_thresholds", "\"warning_after_days\" >= 1 AND \"critical_after_days\" > \"warning_after_days\" AND \"overdue_after_days\" > \"critical_after_days\"");
                });

            migrationBuilder.CreateIndex(
                name: "ux_bank_statement_exception_aging_settings_scope",
                table: "bank_statement_exception_aging_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_statement_exception_aging_settings");
        }
    }
}
