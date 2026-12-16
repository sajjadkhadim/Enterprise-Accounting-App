using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCipBudgetAlertEscalationAndResolution : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "escalation_level",
                table: "fixed_asset_cip_budget_alerts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "is_resolved",
                table: "fixed_asset_cip_budget_alerts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_escalated_at_utc",
                table: "fixed_asset_cip_budget_alerts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "resolved_at_utc",
                table: "fixed_asset_cip_budget_alerts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "resolved_by_user_id",
                table: "fixed_asset_cip_budget_alerts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "severity",
                table: "fixed_asset_cip_budget_alerts",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Warning");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_alerts_tenant_id_company_id_is_ackno",
                table: "fixed_asset_cip_budget_alerts",
                columns: new[] { "tenant_id", "company_id", "is_acknowledged", "is_resolved", "severity" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_cip_budget_alerts_tenant_id_company_id_is_ackno",
                table: "fixed_asset_cip_budget_alerts");

            migrationBuilder.DropColumn(
                name: "escalation_level",
                table: "fixed_asset_cip_budget_alerts");

            migrationBuilder.DropColumn(
                name: "is_resolved",
                table: "fixed_asset_cip_budget_alerts");

            migrationBuilder.DropColumn(
                name: "last_escalated_at_utc",
                table: "fixed_asset_cip_budget_alerts");

            migrationBuilder.DropColumn(
                name: "resolved_at_utc",
                table: "fixed_asset_cip_budget_alerts");

            migrationBuilder.DropColumn(
                name: "resolved_by_user_id",
                table: "fixed_asset_cip_budget_alerts");

            migrationBuilder.DropColumn(
                name: "severity",
                table: "fixed_asset_cip_budget_alerts");
        }
    }
}
