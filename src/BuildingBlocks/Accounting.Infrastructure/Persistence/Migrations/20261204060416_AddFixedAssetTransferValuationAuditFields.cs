using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetTransferValuationAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "new_transfer_value",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "new_valuation_method",
                table: "fixed_asset_transfer_audit_logs",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "previous_transfer_value",
                table: "fixed_asset_transfer_audit_logs",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "previous_valuation_method",
                table: "fixed_asset_transfer_audit_logs",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "new_transfer_value",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "new_valuation_method",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "previous_transfer_value",
                table: "fixed_asset_transfer_audit_logs");

            migrationBuilder.DropColumn(
                name: "previous_valuation_method",
                table: "fixed_asset_transfer_audit_logs");
        }
    }
}
