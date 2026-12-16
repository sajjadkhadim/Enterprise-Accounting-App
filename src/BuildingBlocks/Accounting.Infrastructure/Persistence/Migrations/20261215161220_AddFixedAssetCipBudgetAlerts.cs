using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetCipBudgetAlerts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_cip_budget_alerts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cip_project_id = table.Column<Guid>(type: "uuid", nullable: false),
                    alert_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    approved_budget = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accumulated_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    utilization_percentage = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_acknowledged = table.Column<bool>(type: "boolean", nullable: false),
                    acknowledged_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    acknowledged_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_cip_budget_alerts", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_alerts_tenant_id_company_id_alert_ty",
                table: "fixed_asset_cip_budget_alerts",
                columns: new[] { "tenant_id", "company_id", "alert_type", "created_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_alerts_tenant_id_company_id_cip_proj",
                table: "fixed_asset_cip_budget_alerts",
                columns: new[] { "tenant_id", "company_id", "cip_project_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_alerts_tenant_id_company_id_cip_proj1",
                table: "fixed_asset_cip_budget_alerts",
                columns: new[] { "tenant_id", "company_id", "cip_project_id", "alert_type", "is_acknowledged" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_cip_budget_alerts");
        }
    }
}
