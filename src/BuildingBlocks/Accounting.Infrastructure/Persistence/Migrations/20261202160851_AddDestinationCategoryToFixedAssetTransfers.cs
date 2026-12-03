using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDestinationCategoryToFixedAssetTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "to_category_id",
                table: "fixed_asset_transfers",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_transfers_to_category_id",
                table: "fixed_asset_transfers",
                column: "to_category_id");

            migrationBuilder.AddForeignKey(
                name: "fk_fixed_asset_transfers_fixed_asset_categories_to_category_id",
                table: "fixed_asset_transfers",
                column: "to_category_id",
                principalTable: "fixed_asset_categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_fixed_asset_transfers_fixed_asset_categories_to_category_id",
                table: "fixed_asset_transfers");

            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_transfers_to_category_id",
                table: "fixed_asset_transfers");

            migrationBuilder.DropColumn(
                name: "to_category_id",
                table: "fixed_asset_transfers");
        }
    }
}
