using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBankStatementLineExceptionResolution : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ignore_reason",
                table: "bank_statement_lines",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "resolved_at_utc",
                table: "bank_statement_lines",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "resolved_by_user_id",
                table: "bank_statement_lines",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_bank_statement_lines_ignore_reason",
                table: "bank_statement_lines",
                sql: "(status <> 4) OR (ignore_reason IS NOT NULL AND length(trim(ignore_reason)) > 0)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bank_statement_lines_resolution",
                table: "bank_statement_lines",
                sql: "(status <> 4) OR (resolved_by_user_id IS NOT NULL AND resolved_at_utc IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_bank_statement_lines_ignore_reason",
                table: "bank_statement_lines");

            migrationBuilder.DropCheckConstraint(
                name: "ck_bank_statement_lines_resolution",
                table: "bank_statement_lines");

            migrationBuilder.DropColumn(
                name: "ignore_reason",
                table: "bank_statement_lines");

            migrationBuilder.DropColumn(
                name: "resolved_at_utc",
                table: "bank_statement_lines");

            migrationBuilder.DropColumn(
                name: "resolved_by_user_id",
                table: "bank_statement_lines");
        }
    }
}
