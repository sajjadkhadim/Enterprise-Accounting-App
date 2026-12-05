using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetAcquisitionJournalLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "acquisition_journal_entry_id",
                table: "fixed_assets",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_assets_tenant_id_acquisition_journal_entry_id",
                table: "fixed_assets",
                columns: new[] { "tenant_id", "acquisition_journal_entry_id" },
                unique: true,
                filter: "acquisition_journal_entry_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_assets_tenant_id_acquisition_journal_entry_id",
                table: "fixed_assets");

            migrationBuilder.DropColumn(
                name: "acquisition_journal_entry_id",
                table: "fixed_assets");
        }
    }
}
