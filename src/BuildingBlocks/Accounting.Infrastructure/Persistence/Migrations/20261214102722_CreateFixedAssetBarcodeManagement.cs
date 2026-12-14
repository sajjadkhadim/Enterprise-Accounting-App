using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetBarcodeManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_barcodes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    barcode_value = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    barcode_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_barcodes", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_barcodes_tenant_id_company_id_barcode_value",
                table: "fixed_asset_barcodes",
                columns: new[] { "tenant_id", "company_id", "barcode_value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_barcodes_tenant_id_company_id_fixed_asset_id",
                table: "fixed_asset_barcodes",
                columns: new[] { "tenant_id", "company_id", "fixed_asset_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_barcodes_tenant_id_company_id_is_active",
                table: "fixed_asset_barcodes",
                columns: new[] { "tenant_id", "company_id", "is_active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_barcodes");
        }
    }
}
