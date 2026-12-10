using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetMaintenanceNotificationRecipients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_maintenance_notification_recipients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_maintenance_notification_recipients", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_notification_recipients_tenant_id_c",
                table: "fixed_asset_maintenance_notification_recipients",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_maintenance_notification_recipients_tenant_id_c1",
                table: "fixed_asset_maintenance_notification_recipients",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "user_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_maintenance_notification_recipients");
        }
    }
}
