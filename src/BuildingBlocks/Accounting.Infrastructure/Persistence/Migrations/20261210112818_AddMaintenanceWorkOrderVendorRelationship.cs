using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceWorkOrderVendorRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "vendor_id",
                table: "fixed_asset_maintenance_work_orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_vendors",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vendor_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    contact_person = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    address = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    tax_registration_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_vendors", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_work_orders_vendor_id",
                table: "fixed_asset_maintenance_work_orders",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendors_tenant_id_company_id_is_act",
                table: "fixed_asset_maintenance_vendors",
                columns: new[] { "tenant_id", "company_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_vendors_tenant_id_company_id_vendor",
                table: "fixed_asset_maintenance_vendors",
                columns: new[] { "tenant_id", "company_id", "vendor_name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_fixed_asset_maintenance_work_orders_fixed_asset_maintenance",
                table: "fixed_asset_maintenance_work_orders",
                column: "vendor_id",
                principalTable: "fixed_asset_maintenance_vendors",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_fixed_asset_maintenance_work_orders_fixed_asset_maintenance",
                table: "fixed_asset_maintenance_work_orders");

            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_vendors");

            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_maintenance_work_orders_vendor_id",
                table: "fixed_asset_maintenance_work_orders");

            migrationBuilder.DropColumn(
                name: "vendor_id",
                table: "fixed_asset_maintenance_work_orders");
        }
    }
}
