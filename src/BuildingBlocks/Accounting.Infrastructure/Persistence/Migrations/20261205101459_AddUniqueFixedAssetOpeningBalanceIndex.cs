using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueFixedAssetOpeningBalanceIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ux_fixed_asset_balance_history_opening",
                table: "fixed_asset_balance_history",
                columns: new[] { "tenant_id", "fixed_asset_id" },
                unique: true,
                filter: "movement_type = 'OpeningBalance'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_fixed_asset_balance_history_opening",
                table: "fixed_asset_balance_history");
        }
    }
}
