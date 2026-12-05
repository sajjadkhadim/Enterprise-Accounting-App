using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetBudgets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_budgets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    budget_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fiscal_year = table.Column<int>(type: "integer", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    total_budget_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_budgets", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_budgets_amount", "total_budget_amount > 0");
                    table.CheckConstraint("ck_fixed_asset_budgets_dates", "start_date <= end_date");
                    table.CheckConstraint("ck_fixed_asset_budgets_fiscal_year", "fiscal_year BETWEEN 2000 AND 9999");
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_budget_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    budget_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    expected_acquisition_date = table.Column<DateOnly>(type: "date", nullable: false),
                    planned_quantity = table.Column<int>(type: "integer", nullable: false),
                    unit_budget_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_budget_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_budget_lines", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_budget_lines_quantity", "planned_quantity > 0");
                    table.CheckConstraint("ck_fixed_asset_budget_lines_total_amount", "total_budget_amount > 0");
                    table.CheckConstraint("ck_fixed_asset_budget_lines_unit_amount", "unit_budget_amount > 0");
                    table.ForeignKey(
                        name: "fk_fixed_asset_budget_lines_fixed_asset_budgets_budget_id",
                        column: x => x.budget_id,
                        principalTable: "fixed_asset_budgets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_budget_lines_budget",
                table: "fixed_asset_budget_lines",
                columns: new[] { "tenant_id", "budget_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_budget_lines_budget_id",
                table: "fixed_asset_budget_lines",
                column: "budget_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_budget_lines_category",
                table: "fixed_asset_budget_lines",
                columns: new[] { "tenant_id", "category_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_budgets_year_status",
                table: "fixed_asset_budgets",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fiscal_year", "status" });

            migrationBuilder.CreateIndex(
                name: "ux_fixed_asset_budgets_code",
                table: "fixed_asset_budgets",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "budget_code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_budget_lines");

            migrationBuilder.DropTable(
                name: "fixed_asset_budgets");
        }
    }
}
