using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCipBudgetForecastSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_cip_budget_forecast_snapshots",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cip_project_id = table.Column<Guid>(type: "uuid", nullable: false),
                    forecasted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expected_completion_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    approved_budget = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    actual_cost_at_forecast = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    forecasted_total_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_cip_budget_forecast_snapshots", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_forecast_snapshots_tenant_id_company",
                table: "fixed_asset_cip_budget_forecast_snapshots",
                columns: new[] { "tenant_id", "company_id", "cip_project_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_forecast_snapshots_tenant_id_company1",
                table: "fixed_asset_cip_budget_forecast_snapshots",
                columns: new[] { "tenant_id", "company_id", "cip_project_id", "forecasted_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_cip_budget_forecast_snapshots");
        }
    }
}
