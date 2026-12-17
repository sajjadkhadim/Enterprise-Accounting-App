using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGoodsReceiptJournalEntryReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "journal_entry_id",
                table: "goods_receipts",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_goods_receipts_tenant_id_journal_entry_id",
                table: "goods_receipts",
                columns: new[] { "tenant_id", "journal_entry_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_goods_receipts_tenant_id_journal_entry_id",
                table: "goods_receipts");

            migrationBuilder.DropColumn(
                name: "journal_entry_id",
                table: "goods_receipts");
        }
    }
}
