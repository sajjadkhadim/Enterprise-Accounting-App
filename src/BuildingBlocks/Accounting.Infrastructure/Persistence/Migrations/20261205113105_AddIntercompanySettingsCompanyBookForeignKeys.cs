using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIntercompanySettingsCompanyBookForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "fk_fixed_asset_intercompany_settings_accounting_books_tenant_i",
                table: "fixed_asset_intercompany_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                principalTable: "accounting_books",
                principalColumns: new[] { "tenant_id", "company_id", "id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_fixed_asset_intercompany_settings_companies_tenant_id_compa",
                table: "fixed_asset_intercompany_settings",
                columns: new[] { "tenant_id", "company_id" },
                principalTable: "companies",
                principalColumns: new[] { "tenant_id", "id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_fixed_asset_intercompany_settings_accounting_books_tenant_i",
                table: "fixed_asset_intercompany_settings");

            migrationBuilder.DropForeignKey(
                name: "fk_fixed_asset_intercompany_settings_companies_tenant_id_compa",
                table: "fixed_asset_intercompany_settings");
        }
    }
}
