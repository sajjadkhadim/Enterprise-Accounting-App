using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierPaymentReversal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "reversal_journal_entry_id",
                table: "supplier_payments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "reversed_at_utc",
                table: "supplier_payments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_payments_tenant_id_reversal_journal_entry_id",
                table: "supplier_payments",
                columns: new[] { "tenant_id", "reversal_journal_entry_id" },
                unique: true,
                filter: "reversal_journal_entry_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_supplier_payments_tenant_id_reversal_journal_entry_id",
                table: "supplier_payments");

            migrationBuilder.DropColumn(
                name: "reversal_journal_entry_id",
                table: "supplier_payments");

            migrationBuilder.DropColumn(
                name: "reversed_at_utc",
                table: "supplier_payments");
        }
    }
}
