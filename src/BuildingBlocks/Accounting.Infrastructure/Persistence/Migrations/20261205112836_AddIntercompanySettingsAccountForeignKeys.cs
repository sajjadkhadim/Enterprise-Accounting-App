using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIntercompanySettingsAccountForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "fk_fixed_asset_intercompany_settings_accounts_tenant_id_due_fr",
                table: "fixed_asset_intercompany_settings",
                columns: new[] { "tenant_id", "due_from_account_id" },
                principalTable: "accounts",
                principalColumns: new[] { "tenant_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_fixed_asset_intercompany_settings_accounts_tenant_id_due_to",
                table: "fixed_asset_intercompany_settings",
                columns: new[] { "tenant_id", "due_to_account_id" },
                principalTable: "accounts",
                principalColumns: new[] { "tenant_id", "id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_fixed_asset_intercompany_settings_accounts_tenant_id_due_fr",
                table: "fixed_asset_intercompany_settings");

            migrationBuilder.DropForeignKey(
                name: "fk_fixed_asset_intercompany_settings_accounts_tenant_id_due_to",
                table: "fixed_asset_intercompany_settings");
        }
    }
}
