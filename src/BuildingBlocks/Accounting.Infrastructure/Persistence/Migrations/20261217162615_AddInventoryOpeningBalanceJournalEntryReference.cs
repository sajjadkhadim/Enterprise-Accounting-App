using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryOpeningBalanceJournalEntryReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "journal_entry_id",
                table: "inventory_opening_balances",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_inventory_opening_balances_tenant_id_journal_entry_id",
                table: "inventory_opening_balances",
                columns: new[] { "tenant_id", "journal_entry_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_inventory_opening_balances_tenant_id_journal_entry_id",
                table: "inventory_opening_balances");

            migrationBuilder.DropColumn(
                name: "journal_entry_id",
                table: "inventory_opening_balances");
        }
    }
}
