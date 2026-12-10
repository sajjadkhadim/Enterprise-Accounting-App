using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetInsuranceNotificationSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_notification_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    renewal_reminders_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    first_reminder_days = table.Column<int>(type: "integer", nullable: false),
                    second_reminder_days = table.Column<int>(type: "integer", nullable: false),
                    third_reminder_days = table.Column<int>(type: "integer", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_insurance_notification_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_notification_recipients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    notification_settings_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_insurance_notification_recipients", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_insurance_notification_recipients_fixed_asset_i",
                        column: x => x.notification_settings_id,
                        principalTable: "fixed_asset_insurance_notification_settings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_notification_recipients_notification_",
                table: "fixed_asset_insurance_notification_recipients",
                column: "notification_settings_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_notification_recipients_tenant_id_com",
                table: "fixed_asset_insurance_notification_recipients",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_notification_recipients_tenant_id_com1",
                table: "fixed_asset_insurance_notification_recipients",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "notification_settings_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_notification_settings_tenant_id_compa",
                table: "fixed_asset_insurance_notification_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_notification_recipients");

            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_notification_settings");
        }
    }
}
