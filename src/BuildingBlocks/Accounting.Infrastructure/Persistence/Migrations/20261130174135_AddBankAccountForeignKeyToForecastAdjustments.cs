using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBankAccountForeignKeyToForecastAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i1",
                table: "forecast_adjustments",
                newName: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i2");

            migrationBuilder.RenameIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i",
                table: "forecast_adjustments",
                newName: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i1");

            migrationBuilder.CreateIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i",
                table: "forecast_adjustments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_account_id" });

            migrationBuilder.AddForeignKey(
                name: "fk_forecast_adjustments_bank_accounts_tenant_id_company_id_acc",
                table: "forecast_adjustments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_account_id" },
                principalTable: "bank_accounts",
                principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_forecast_adjustments_bank_accounts_tenant_id_company_id_acc",
                table: "forecast_adjustments");

            migrationBuilder.DropIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i",
                table: "forecast_adjustments");

            migrationBuilder.RenameIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i2",
                table: "forecast_adjustments",
                newName: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i1");

            migrationBuilder.RenameIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i1",
                table: "forecast_adjustments",
                newName: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i");
        }
    }
}
