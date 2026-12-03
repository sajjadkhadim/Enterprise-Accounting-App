using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceFixedAssetTransferWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "cancelled_at_utc",
                table: "fixed_asset_transfers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "destination_journal_entry_id",
                table: "fixed_asset_transfers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "destination_reversal_journal_entry_id",
                table: "fixed_asset_transfers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "reversed_at_utc",
                table: "fixed_asset_transfers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "source_journal_entry_id",
                table: "fixed_asset_transfers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "source_reversal_journal_entry_id",
                table: "fixed_asset_transfers",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cancelled_at_utc",
                table: "fixed_asset_transfers");

            migrationBuilder.DropColumn(
                name: "destination_journal_entry_id",
                table: "fixed_asset_transfers");

            migrationBuilder.DropColumn(
                name: "destination_reversal_journal_entry_id",
                table: "fixed_asset_transfers");

            migrationBuilder.DropColumn(
                name: "reversed_at_utc",
                table: "fixed_asset_transfers");

            migrationBuilder.DropColumn(
                name: "source_journal_entry_id",
                table: "fixed_asset_transfers");

            migrationBuilder.DropColumn(
                name: "source_reversal_journal_entry_id",
                table: "fixed_asset_transfers");
        }
    }
}
