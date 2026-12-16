using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCipBudgetNotificationSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_cip_budget_notification_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    notifications_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_cip_budget_notification_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_cip_budget_notification_recipients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    settings_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_cip_budget_notification_recipients", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_cip_budget_notification_recipients_fixed_asset_",
                        column: x => x.settings_id,
                        principalTable: "fixed_asset_cip_budget_notification_settings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_notification_recipients_settings_id",
                table: "fixed_asset_cip_budget_notification_recipients",
                column: "settings_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_notification_recipients_tenant_id_co",
                table: "fixed_asset_cip_budget_notification_recipients",
                columns: new[] { "tenant_id", "company_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_notification_recipients_tenant_id_co1",
                table: "fixed_asset_cip_budget_notification_recipients",
                columns: new[] { "tenant_id", "company_id", "settings_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_cip_budget_notification_settings_tenant_id_comp",
                table: "fixed_asset_cip_budget_notification_settings",
                columns: new[] { "tenant_id", "company_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_cip_budget_notification_recipients");

            migrationBuilder.DropTable(
                name: "fixed_asset_cip_budget_notification_settings");
        }
    }
}
