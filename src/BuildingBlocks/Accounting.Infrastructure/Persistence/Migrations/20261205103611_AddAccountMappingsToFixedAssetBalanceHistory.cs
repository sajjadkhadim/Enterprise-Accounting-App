using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    public partial class AddAccountMappingsToFixedAssetBalanceHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "accumulated_depreciation_account_id",
                table: "fixed_asset_balance_history",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "asset_account_id",
                table: "fixed_asset_balance_history",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE fixed_asset_balance_history AS history
                SET
                    asset_account_id = category.asset_account_id,
                    accumulated_depreciation_account_id =
                        category.accumulated_depreciation_account_id
                FROM fixed_asset_categories AS category
                WHERE category.id = history.category_id
                  AND category.tenant_id = history.tenant_id
                  AND category.company_id = history.company_id
                  AND category.accounting_book_id = history.accounting_book_id;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "asset_account_id",
                table: "fixed_asset_balance_history",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "accumulated_depreciation_account_id",
                table: "fixed_asset_balance_history",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "accumulated_depreciation_account_id",
                table: "fixed_asset_balance_history");

            migrationBuilder.DropColumn(
                name: "asset_account_id",
                table: "fixed_asset_balance_history");
        }
    }
}