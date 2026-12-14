using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetDepreciationAssumptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_depreciation_assumptions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    effective_from_date = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to_date = table.Column<DateOnly>(type: "date", nullable: true),
                    acquisition_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    residual_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    depreciation_method = table.Column<int>(type: "integer", nullable: false),
                    depreciation_frequency = table.Column<int>(type: "integer", nullable: false),
                    useful_life_months = table.Column<int>(type: "integer", nullable: false),
                    estimated_total_units = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_depreciation_assumptions", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_depreciation_assumptions_dates", "\"effective_to_date\" IS NULL OR \"effective_to_date\" >= \"effective_from_date\"");
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a",
                table: "fixed_asset_depreciation_assumptions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id", "effective_from_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_depreciation_assumptions_tenant_id_company_id_a1",
                table: "fixed_asset_depreciation_assumptions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id", "effective_to_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_depreciation_assumptions");
        }
    }
}
