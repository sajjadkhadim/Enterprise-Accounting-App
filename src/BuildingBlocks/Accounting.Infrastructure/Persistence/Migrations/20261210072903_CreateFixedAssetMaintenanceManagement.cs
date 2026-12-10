using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetMaintenanceManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    maintenance_type = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    interval_in_days = table.Column<int>(type: "integer", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    next_due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    last_completed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_work_orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    maintenance_schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    work_order_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    maintenance_type = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    vendor_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    vendor_contact = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    scheduled_date = table.Column<DateOnly>(type: "date", nullable: false),
                    started_date = table.Column<DateOnly>(type: "date", nullable: true),
                    completed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    estimated_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    actual_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    completion_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    completed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_work_orders", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_schedules_tenant_id_company_id_acco",
                table: "fixed_asset_maintenance_schedules",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "next_due_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_schedules_tenant_id_company_id_acco1",
                table: "fixed_asset_maintenance_schedules",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_work_orders_tenant_id_company_id_ac",
                table: "fixed_asset_maintenance_work_orders",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "work_order_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_work_orders_tenant_id_company_id_ac1",
                table: "fixed_asset_maintenance_work_orders",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id", "scheduled_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_work_orders_tenant_id_company_id_ac2",
                table: "fixed_asset_maintenance_work_orders",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status", "scheduled_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_schedules");

            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_work_orders");
        }
    }
}
