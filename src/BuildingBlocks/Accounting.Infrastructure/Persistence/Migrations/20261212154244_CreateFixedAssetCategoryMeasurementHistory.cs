using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetCategoryMeasurementHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_category_measurement_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    measurement_model = table.Column<int>(type: "integer", nullable: false),
                    effective_from_date = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to_date = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_category_measurement_history", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_category_measurement_history_tenant_id_company_",
                table: "fixed_asset_category_measurement_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_category_id", "effective_from_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_category_measurement_history_tenant_id_company_1",
                table: "fixed_asset_category_measurement_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_category_id", "effective_to_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_category_measurement_history");
        }
    }
}
