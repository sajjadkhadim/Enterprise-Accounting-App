using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDepreciationAssumptionsDateRangeConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE EXTENSION IF NOT EXISTS btree_gist;

                ALTER TABLE fixed_asset_depreciation_assumptions
                ADD CONSTRAINT ex_fixed_asset_depreciation_assumptions_no_overlap
                EXCLUDE USING gist
                (
                    tenant_id WITH =,
                    company_id WITH =,
                    accounting_book_id WITH =,
                    fixed_asset_id WITH =,
                    daterange(
                        effective_from_date,
                        CASE
                            WHEN effective_to_date IS NULL
                                THEN 'infinity'::date
                            ELSE effective_to_date + 1
                        END,
                        '[)'
                    ) WITH &&
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE fixed_asset_depreciation_assumptions
                DROP CONSTRAINT IF EXISTS
                ex_fixed_asset_depreciation_assumptions_no_overlap;
                """);
        }
    }
}
