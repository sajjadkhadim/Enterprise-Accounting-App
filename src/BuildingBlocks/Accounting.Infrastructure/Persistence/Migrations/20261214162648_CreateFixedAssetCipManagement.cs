using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetCipManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_cip_costs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cip_project_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cost_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    cost_category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    transaction_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    vendor_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    source_document_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_capitalized = table.Column<bool>(type: "boolean", nullable: false),
                    capitalized_fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: true),
                    capitalized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_cip_costs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_cip_projects",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    project_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    project_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    start_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expected_completion_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    actual_completion_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    total_accumulated_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "AED"),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_cip_projects", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_costs_tenant_id_company_id_capitalized_fixe",
                table: "fixed_asset_cip_costs",
                columns: new[] { "tenant_id", "company_id", "capitalized_fixed_asset_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_costs_tenant_id_company_id_cip_project_id_t",
                table: "fixed_asset_cip_costs",
                columns: new[] { "tenant_id", "company_id", "cip_project_id", "transaction_date_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_costs_tenant_id_company_id_cost_reference",
                table: "fixed_asset_cip_costs",
                columns: new[] { "tenant_id", "company_id", "cost_reference" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_projects_tenant_id_company_id_project_code",
                table: "fixed_asset_cip_projects",
                columns: new[] { "tenant_id", "company_id", "project_code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_projects_tenant_id_company_id_start_date_utc",
                table: "fixed_asset_cip_projects",
                columns: new[] { "tenant_id", "company_id", "start_date_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_projects_tenant_id_company_id_status",
                table: "fixed_asset_cip_projects",
                columns: new[] { "tenant_id", "company_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_cip_costs");

            migrationBuilder.DropTable(
                name: "fixed_asset_cip_projects");
        }
    }
}
