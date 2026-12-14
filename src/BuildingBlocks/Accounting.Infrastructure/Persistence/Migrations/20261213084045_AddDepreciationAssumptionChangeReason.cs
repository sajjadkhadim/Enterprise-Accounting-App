
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    public partial class AddDepreciationAssumptionChangeReason : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "change_reason",
                table: "fixed_asset_depreciation_assumptions",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.Sql(
                """
                WITH ranked_assumptions AS
                (
                    SELECT
                        id,
                        ROW_NUMBER() OVER (
                            PARTITION BY
                                tenant_id,
                                company_id,
                                accounting_book_id,
                                fixed_asset_id
                            ORDER BY
                                effective_from_date,
                                created_at_utc,
                                id
                        ) AS row_number
                    FROM fixed_asset_depreciation_assumptions
                )
                UPDATE fixed_asset_depreciation_assumptions AS assumptions
                SET change_reason = 1
                FROM ranked_assumptions AS ranked
                WHERE assumptions.id = ranked.id
                  AND ranked.row_number = 1;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "change_reason",
                table: "fixed_asset_depreciation_assumptions");
        }
    }
}
