using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryAdjustmentJournalEntryReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "journal_entry_id",
                table: "inventory_adjustments",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_inventory_adjustments_tenant_id_journal_entry_id",
                table: "inventory_adjustments",
                columns: new[] { "tenant_id", "journal_entry_id" });

            migrationBuilder.CreateIndex(
                name: "ix_goods_issues_tenant_id_journal_entry_id",
                table: "goods_issues",
                columns: new[] { "tenant_id", "journal_entry_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_inventory_adjustments_tenant_id_journal_entry_id",
                table: "inventory_adjustments");

            migrationBuilder.DropIndex(
                name: "ix_goods_issues_tenant_id_journal_entry_id",
                table: "goods_issues");

            migrationBuilder.DropColumn(
                name: "journal_entry_id",
                table: "inventory_adjustments");
        }
    }
}
