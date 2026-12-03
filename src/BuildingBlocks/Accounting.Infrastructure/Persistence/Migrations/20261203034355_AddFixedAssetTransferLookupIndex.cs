using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetTransferLookupIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_transfers_tenant_id_fixed_asset_id_status",
                table: "fixed_asset_transfers",
                columns: new[] { "tenant_id", "fixed_asset_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_transfers_tenant_id_fixed_asset_id_status",
                table: "fixed_asset_transfers");
        }
    }
}
