using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetProductionCapacity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "estimated_total_units",
                table: "fixed_assets",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "production_unit_of_measure",
                table: "fixed_assets",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_assets_estimated_total_units",
                table: "fixed_assets",
                sql: "estimated_total_units IS NULL OR estimated_total_units > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_assets_production_unit_of_measure",
                table: "fixed_assets",
                sql: "(estimated_total_units IS NULL AND production_unit_of_measure IS NULL) OR (estimated_total_units IS NOT NULL AND production_unit_of_measure IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_assets_estimated_total_units",
                table: "fixed_assets");

            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_assets_production_unit_of_measure",
                table: "fixed_assets");

            migrationBuilder.DropColumn(
                name: "estimated_total_units",
                table: "fixed_assets");

            migrationBuilder.DropColumn(
                name: "production_unit_of_measure",
                table: "fixed_assets");
        }
    }
}
