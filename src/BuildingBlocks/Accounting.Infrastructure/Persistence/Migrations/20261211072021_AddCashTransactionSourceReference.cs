using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCashTransactionSourceReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "source_reference_id",
                table: "cash_transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "source_reference_type",
                table: "cash_transactions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_cash_transactions_tenant_id_company_id_accounting_book_id_s",
                table: "cash_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "source_reference_type", "source_reference_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_cash_transactions_tenant_id_company_id_accounting_book_id_s",
                table: "cash_transactions");

            migrationBuilder.DropColumn(
                name: "source_reference_id",
                table: "cash_transactions");

            migrationBuilder.DropColumn(
                name: "source_reference_type",
                table: "cash_transactions");
        }
    }
}
