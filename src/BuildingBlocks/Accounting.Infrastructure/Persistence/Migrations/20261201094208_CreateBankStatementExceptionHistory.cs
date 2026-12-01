using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateBankStatementExceptionHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_bank_statement_line_tenant_id_id",
                table: "bank_statement_lines",
                columns: new[] { "tenant_id", "id" });

            migrationBuilder.CreateTable(
                name: "bank_statement_exception_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_statement_exception_history", x => x.id);
                    table.CheckConstraint("ck_bank_statement_exception_history_action", "action IN ('Ignored', 'Reinstated')");
                    table.CheckConstraint("ck_bank_statement_exception_history_reason", "length(trim(reason)) > 0");
                    table.ForeignKey(
                        name: "fk_bank_statement_exception_history_bank_statement_line_tenant",
                        columns: x => new { x.tenant_id, x.bank_statement_line_id },
                        principalTable: "bank_statement_lines",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_exception_history_tenant_id_bank_statement_id",
                table: "bank_statement_exception_history",
                columns: new[] { "tenant_id", "bank_statement_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_exception_history_tenant_id_bank_statement_l",
                table: "bank_statement_exception_history",
                columns: new[] { "tenant_id", "bank_statement_line_id" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_exception_history_tenant_id_company_id_accou",
                table: "bank_statement_exception_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_statement_line_id", "performed_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_statement_exception_history");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_bank_statement_line_tenant_id_id",
                table: "bank_statement_lines");
        }
    }
}
