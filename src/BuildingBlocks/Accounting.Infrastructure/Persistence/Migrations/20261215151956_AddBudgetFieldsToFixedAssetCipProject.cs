using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBudgetFieldsToFixedAssetCipProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "approved_budget",
                table: "fixed_asset_cip_projects",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "budget_approved_at_utc",
                table: "fixed_asset_cip_projects",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "budget_approved_by_user_id",
                table: "fixed_asset_cip_projects",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "approved_budget",
                table: "fixed_asset_cip_projects");

            migrationBuilder.DropColumn(
                name: "budget_approved_at_utc",
                table: "fixed_asset_cip_projects");

            migrationBuilder.DropColumn(
                name: "budget_approved_by_user_id",
                table: "fixed_asset_cip_projects");
        }
    }
}
