using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNoDepreciationPeriodSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_depreciations_amount",
                table: "fixed_asset_depreciations");

            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_depreciations_units_produced",
                table: "fixed_asset_depreciations");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_depreciations_amount",
                table: "fixed_asset_depreciations",
                sql: "depreciation_amount >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_depreciations_status_amount",
                table: "fixed_asset_depreciations",
                sql: "((status = 5 AND depreciation_amount = 0 AND journal_entry_id IS NULL) OR (status <> 5 AND depreciation_amount > 0))");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_depreciations_units_produced",
                table: "fixed_asset_depreciations",
                sql: "units_produced IS NULL OR units_produced >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_depreciations_amount",
                table: "fixed_asset_depreciations");

            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_depreciations_status_amount",
                table: "fixed_asset_depreciations");

            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_depreciations_units_produced",
                table: "fixed_asset_depreciations");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_depreciations_amount",
                table: "fixed_asset_depreciations",
                sql: "depreciation_amount > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_depreciations_units_produced",
                table: "fixed_asset_depreciations",
                sql: "units_produced IS NULL OR units_produced > 0");
        }
    }
}
