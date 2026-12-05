using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetTransferBalanceSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "new_accumulated_depreciation",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "new_accumulated_impairment",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "new_acquisition_cost",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "new_net_book_value",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "new_revaluation_adjustment",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "previous_accumulated_depreciation",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "previous_accumulated_impairment",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "previous_acquisition_cost",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "previous_net_book_value",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "previous_revaluation_adjustment",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "new_accumulated_depreciation",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "new_accumulated_impairment",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "new_acquisition_cost",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "new_net_book_value",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "new_revaluation_adjustment",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "previous_accumulated_depreciation",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "previous_accumulated_impairment",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "previous_acquisition_cost",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "previous_net_book_value",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "previous_revaluation_adjustment",
                table: "fixed_asset_transfer_audit_logs");
        }
    }
}
