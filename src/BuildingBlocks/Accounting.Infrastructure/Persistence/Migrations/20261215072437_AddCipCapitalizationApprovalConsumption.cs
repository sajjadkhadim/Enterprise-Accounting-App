using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCipCapitalizationApprovalConsumption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "capitalized_fixed_asset_id",
                table: "fixed_asset_cip_capitalization_approvals",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "consumed_at_utc",
                table: "fixed_asset_cip_capitalization_approvals",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_capitalization_approvals_capitalized_fixed_",
                table: "fixed_asset_cip_capitalization_approvals",
                column: "capitalized_fixed_asset_id",
                unique: true,
                filter: "capitalized_fixed_asset_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_cip_capitalization_approvals_capitalized_fixed_",
                table: "fixed_asset_cip_capitalization_approvals");

            migrationBuilder.DropColumn(
                name: "capitalized_fixed_asset_id",
                table: "fixed_asset_cip_capitalization_approvals");

            migrationBuilder.DropColumn(
                name: "consumed_at_utc",
                table: "fixed_asset_cip_capitalization_approvals");
        }
    }
}
