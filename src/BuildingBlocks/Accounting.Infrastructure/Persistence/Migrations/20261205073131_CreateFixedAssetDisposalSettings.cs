using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetDisposalSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_disposal_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    disposal_proceeds_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gain_on_disposal_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    loss_on_disposal_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accumulated_impairment_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_disposal_settings", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_disposal_settings_tenant_id_accounting_book_id",
                table: "fixed_asset_disposal_settings",
                columns: new[] { "tenant_id", "accounting_book_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_disposal_settings_tenant_id_company_id_accounti",
                table: "fixed_asset_disposal_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_disposal_settings");
        }
    }
}
