using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddJournalEntryReferenceToSupplierPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "journal_entry_id",
                table: "supplier_payments",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_payments_tenant_id_journal_entry_id",
                table: "supplier_payments",
                columns: new[] { "tenant_id", "journal_entry_id" },
                unique: true,
                filter: "journal_entry_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_supplier_payments_tenant_id_journal_entry_id",
                table: "supplier_payments");

            migrationBuilder.DropColumn(
                name: "journal_entry_id",
                table: "supplier_payments");
        }
    }
}
