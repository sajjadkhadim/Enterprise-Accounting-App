using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitsProducedToFixedAssetDepreciations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "units_produced",
                table: "fixed_asset_depreciations",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_depreciations_units_produced",
                table: "fixed_asset_depreciations",
                sql: "units_produced IS NULL OR units_produced > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_depreciations_units_produced",
                table: "fixed_asset_depreciations");

            migrationBuilder.DropColumn(
                name: "units_produced",
                table: "fixed_asset_depreciations");
        }
    }
}
