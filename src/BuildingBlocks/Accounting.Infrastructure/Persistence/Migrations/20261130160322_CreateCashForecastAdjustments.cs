using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateCashForecastAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "forecast_adjustments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    adjustment_type = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    expected_date = table.Column<DateOnly>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_forecast_adjustments", x => x.id);
                    table.CheckConstraint("ck_forecast_adjustments_adjustment_type", "adjustment_type IN (1, 2)");
                    table.CheckConstraint("ck_forecast_adjustments_amount", "amount > 0");
                    table.CheckConstraint("ck_forecast_adjustments_status", "status IN (1, 2, 3, 4, 5)");
                    table.ForeignKey(
                        name: "fk_forecast_adjustments_accounting_books_tenant_id_accounting_",
                        columns: x => new { x.tenant_id, x.accounting_book_id },
                        principalTable: "accounting_books",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_forecast_adjustments_companies_tenant_id_company_id",
                        columns: x => new { x.tenant_id, x.company_id },
                        principalTable: "companies",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_forecast_adjustments_tenant_id_accounting_book_id",
                table: "forecast_adjustments",
                columns: new[] { "tenant_id", "accounting_book_id" });

            migrationBuilder.CreateIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i",
                table: "forecast_adjustments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "reference" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_forecast_adjustments_tenant_id_company_id_accounting_book_i1",
                table: "forecast_adjustments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status", "expected_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "forecast_adjustments");
        }
    }
}
