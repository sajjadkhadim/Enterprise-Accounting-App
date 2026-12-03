using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetIntercompanySettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_intercompany_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    due_from_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    due_to_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_intercompany_settings", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_intercompany_settings_tenant_id_company_id_acco",
                table: "fixed_asset_intercompany_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_intercompany_settings_tenant_id_due_from_accoun",
                table: "fixed_asset_intercompany_settings",
                columns: new[] { "tenant_id", "due_from_account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_intercompany_settings_tenant_id_due_to_account_",
                table: "fixed_asset_intercompany_settings",
                columns: new[] { "tenant_id", "due_to_account_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_intercompany_settings");
        }
    }
}
