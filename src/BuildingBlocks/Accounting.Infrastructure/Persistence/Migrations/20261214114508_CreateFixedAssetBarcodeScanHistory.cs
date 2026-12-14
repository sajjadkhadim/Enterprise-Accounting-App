using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetBarcodeScanHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_barcode_scans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    barcode_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scanned_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scanned_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    device_identifier = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_barcode_scans", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_barcode_scans_tenant_id_company_id_barcode_id_s",
                table: "fixed_asset_barcode_scans",
                columns: new[] { "tenant_id", "company_id", "barcode_id", "scanned_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_barcode_scans_tenant_id_company_id_fixed_asset_",
                table: "fixed_asset_barcode_scans",
                columns: new[] { "tenant_id", "company_id", "fixed_asset_id", "scanned_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_barcode_scans_tenant_id_scanned_by_user_id_scan",
                table: "fixed_asset_barcode_scans",
                columns: new[] { "tenant_id", "scanned_by_user_id", "scanned_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_barcode_scans");
        }
    }
}
