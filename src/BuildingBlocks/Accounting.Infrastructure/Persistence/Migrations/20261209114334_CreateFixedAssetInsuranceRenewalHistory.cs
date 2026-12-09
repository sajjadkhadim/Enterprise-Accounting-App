using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetInsuranceRenewalHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_renewal_histories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    renewed_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_policy_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    renewed_policy_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    original_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    original_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    renewed_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    renewed_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    previous_coverage_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    new_coverage_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    previous_premium_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    new_premium_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    renewed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    renewed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_insurance_renewal_histories", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_renewal_histories_tenant_id_company_i",
                table: "fixed_asset_insurance_renewal_histories",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "original_policy_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_renewal_histories_tenant_id_company_i1",
                table: "fixed_asset_insurance_renewal_histories",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "renewed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_renewal_histories_tenant_id_company_i2",
                table: "fixed_asset_insurance_renewal_histories",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "renewed_policy_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_renewal_histories");
        }
    }
}
