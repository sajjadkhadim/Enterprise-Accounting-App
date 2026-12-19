using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierPaymentMatchingToBankStatementLines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "supplier_payment_id",
                table: "bank_statement_lines",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_lines_tenant_id_supplier_payment_id",
                table: "bank_statement_lines",
                columns: new[] { "tenant_id", "supplier_payment_id" },
                unique: true,
                filter: "supplier_payment_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_bank_statement_lines_tenant_id_supplier_payment_id",
                table: "bank_statement_lines");

            migrationBuilder.DropColumn(
                name: "supplier_payment_id",
                table: "bank_statement_lines");
        }
    }
}
