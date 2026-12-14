
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BackfillFixedAssetCategoryMeasurementHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO fixed_asset_category_measurement_history
                (
                    id,
                    tenant_id,
                    company_id,
                    accounting_book_id,
                    fixed_asset_category_id,
                    measurement_model,
                    effective_from_date,
                    effective_to_date,
                    created_at_utc
                )
                SELECT
                    gen_random_uuid(),
                    c.tenant_id,
                    c.company_id,
                    c.accounting_book_id,
                    c.id,
                    c.measurement_model,
                    (c.created_at_utc AT TIME ZONE 'UTC')::date,
                    NULL,
                    c.created_at_utc
                FROM fixed_asset_categories AS c
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM fixed_asset_category_measurement_history AS h
                    WHERE h.fixed_asset_category_id = c.id
                      AND h.tenant_id = c.tenant_id
                      AND h.company_id = c.company_id
                      AND h.accounting_book_id = c.accounting_book_id
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Intentionally empty.
            // Backfilled records are retained to avoid deleting legitimate
            // measurement history during migration rollback.
        }
    }
}
