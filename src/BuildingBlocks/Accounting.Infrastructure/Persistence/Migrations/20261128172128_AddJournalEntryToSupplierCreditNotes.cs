using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddJournalEntryToSupplierCreditNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "journal_entry_id",
                table: "supplier_credit_notes",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_notes_tenant_id_journal_entry_id",
                table: "supplier_credit_notes",
                columns: new[] { "tenant_id", "journal_entry_id" },
                unique: true,
                filter: "journal_entry_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_supplier_credit_notes_tenant_id_journal_entry_id",
                table: "supplier_credit_notes");

            migrationBuilder.DropColumn(
                name: "journal_entry_id",
                table: "supplier_credit_notes");
        }
    }
}
