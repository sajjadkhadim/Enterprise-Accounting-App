using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceFixedAssetDisposalValuation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "accumulated_impairment",
                table: "fixed_asset_disposals",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "gain_or_loss",
                table: "fixed_asset_disposals",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "revaluation_adjustment",
                table: "fixed_asset_disposals",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_disposals_accumulated_impairment",
                table: "fixed_asset_disposals",
                sql: "accumulated_impairment >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_disposals_net_book_value",
                table: "fixed_asset_disposals",
                sql: "net_book_value >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_disposals_accumulated_impairment",
                table: "fixed_asset_disposals");

            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_disposals_net_book_value",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "accumulated_impairment",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "gain_or_loss",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "revaluation_adjustment",
                table: "fixed_asset_disposals");
        }
    }
}
