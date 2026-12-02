using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    asset_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accumulated_depreciation_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    depreciation_expense_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    default_depreciation_method = table.Column<int>(type: "integer", nullable: false),
                    default_useful_life_months = table.Column<int>(type: "integer", nullable: false),
                    default_residual_value_percentage = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_categories", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_categories_residual_percentage", "default_residual_value_percentage >= 0 AND default_residual_value_percentage <= 100");
                    table.CheckConstraint("ck_fixed_asset_categories_useful_life", "default_useful_life_months > 0");
                });

            migrationBuilder.CreateTable(
                name: "fixed_assets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    asset_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    serial_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    acquisition_type = table.Column<int>(type: "integer", nullable: false),
                    acquisition_date = table.Column<DateOnly>(type: "date", nullable: false),
                    capitalization_date = table.Column<DateOnly>(type: "date", nullable: true),
                    acquisition_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    residual_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accumulated_depreciation = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    depreciation_method = table.Column<int>(type: "integer", nullable: false),
                    depreciation_frequency = table.Column<int>(type: "integer", nullable: false),
                    useful_life_months = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_assets", x => x.id);
                    table.CheckConstraint("ck_fixed_assets_accumulated_depreciation", "accumulated_depreciation >= 0 AND accumulated_depreciation <= acquisition_cost - residual_value");
                    table.CheckConstraint("ck_fixed_assets_acquisition_cost", "acquisition_cost > 0");
                    table.CheckConstraint("ck_fixed_assets_residual_value", "residual_value >= 0 AND residual_value <= acquisition_cost");
                    table.CheckConstraint("ck_fixed_assets_useful_life", "useful_life_months > 0");
                    table.ForeignKey(
                        name: "fk_fixed_assets_fixed_asset_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "fixed_asset_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_depreciations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    depreciation_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accumulated_depreciation_before = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accumulated_depreciation_after = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    reversed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_depreciations", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_depreciations_accumulated", "accumulated_depreciation_before >= 0 AND accumulated_depreciation_after >= accumulated_depreciation_before");
                    table.CheckConstraint("ck_fixed_asset_depreciations_amount", "depreciation_amount > 0");
                    table.CheckConstraint("ck_fixed_asset_depreciations_period", "period_end_date >= period_start_date");
                    table.ForeignKey(
                        name: "fk_fixed_asset_depreciations_fixed_assets_fixed_asset_id",
                        column: x => x.fixed_asset_id,
                        principalTable: "fixed_assets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_disposals",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    disposal_method = table.Column<int>(type: "integer", nullable: false),
                    disposal_date = table.Column<DateOnly>(type: "date", nullable: false),
                    original_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accumulated_depreciation = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    net_book_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    disposal_proceeds = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_disposals", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_disposals_accumulated_depreciation", "accumulated_depreciation >= 0 AND accumulated_depreciation <= original_cost");
                    table.CheckConstraint("ck_fixed_asset_disposals_original_cost", "original_cost > 0");
                    table.CheckConstraint("ck_fixed_asset_disposals_proceeds", "disposal_proceeds >= 0");
                    table.ForeignKey(
                        name: "fk_fixed_asset_disposals_fixed_assets_fixed_asset_id",
                        column: x => x.fixed_asset_id,
                        principalTable: "fixed_assets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_transfers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_accounting_book_id = table.Column<Guid>(type: "uuid", nullable: true),
                    to_accounting_book_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transfer_date = table.Column<DateOnly>(type: "date", nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_transfers", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_transfers_fixed_assets_fixed_asset_id",
                        column: x => x.fixed_asset_id,
                        principalTable: "fixed_assets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_categories_tenant_id_company_id_accounting_book",
                table: "fixed_asset_categories",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_categories_tenant_id_company_id_accounting_book1",
                table: "fixed_asset_categories",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_depreciations_fixed_asset_id",
                table: "fixed_asset_depreciations",
                column: "fixed_asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_depreciations_tenant_id_company_id_accounting_b",
                table: "fixed_asset_depreciations",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_depreciations_tenant_id_company_id_accounting_b1",
                table: "fixed_asset_depreciations",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id", "period_start_date", "period_end_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_disposals_fixed_asset_id",
                table: "fixed_asset_disposals",
                column: "fixed_asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_disposals_tenant_id_company_id_accounting_book_",
                table: "fixed_asset_disposals",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "disposal_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_disposals_tenant_id_company_id_accounting_book_1",
                table: "fixed_asset_disposals",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_transfers_fixed_asset_id",
                table: "fixed_asset_transfers",
                column: "fixed_asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_transfers_tenant_id_company_id_accounting_book_",
                table: "fixed_asset_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_transfers_tenant_id_company_id_accounting_book_1",
                table: "fixed_asset_transfers",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "transfer_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_assets_category_id",
                table: "fixed_assets",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_assets_tenant_id_company_id_accounting_book_id_asset_",
                table: "fixed_assets",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "asset_code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_assets_tenant_id_company_id_accounting_book_id_catego",
                table: "fixed_assets",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "category_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_assets_tenant_id_company_id_accounting_book_id_status",
                table: "fixed_assets",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_depreciations");

            migrationBuilder.DropTable(
                name: "fixed_asset_disposals");

            migrationBuilder.DropTable(
                name: "fixed_asset_transfers");

            migrationBuilder.DropTable(
                name: "fixed_assets");

            migrationBuilder.DropTable(
                name: "fixed_asset_categories");
        }
    }
}
