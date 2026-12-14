using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueCurrentDepreciationAssumptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a1",
                table: "fixed_asset_depreciation_assumptions",
                newName: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a2");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a",
                table: "fixed_asset_depreciation_assumptions",
                newName: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a1");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a",
                table: "fixed_asset_depreciation_assumptions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id" },
                unique: true,
                filter: "\"effective_to_date\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a",
                table: "fixed_asset_depreciation_assumptions");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a2",
                table: "fixed_asset_depreciation_assumptions",
                newName: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a1");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a1",
                table: "fixed_asset_depreciation_assumptions",
                newName: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a");
        }
    }
}
