
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceFixedAssetDisposalWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_disposals_tenant_id_company_id_accounting_book_1",
                table: "fixed_asset_disposals");

            migrationBuilder.AddColumn<DateTime>(
                name: "approved_at_utc",
                table: "fixed_asset_disposals",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "disposal_costs",
                table: "fixed_asset_disposals",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "disposal_percentage",
                table: "fixed_asset_disposals",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "disposal_scope",
                table: "fixed_asset_disposals",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "rejected_at_utc",
                table: "fixed_asset_disposals",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rejection_reason",
                table: "fixed_asset_disposals",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "fixed_asset_disposals",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "submitted_at_utc",
                table: "fixed_asset_disposals",
                type: "timestamp with time zone",
                nullable: true);

            // Backfill existing disposal records before applying constraints.
            // Existing records are treated as full disposals.
            migrationBuilder.Sql("""
                UPDATE fixed_asset_disposals
                SET disposal_scope = 1,
                    disposal_percentage = 100,
                    status = CASE
                        WHEN posted_at_utc IS NOT NULL THEN 5
                        ELSE 1
                    END;
                """);

            // Remove temporary defaults used to populate existing rows.
            migrationBuilder.AlterColumn<decimal>(
                name: "disposal_percentage",
                table: "fixed_asset_disposals",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "disposal_scope",
                table: "fixed_asset_disposals",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "status",
                table: "fixed_asset_disposals",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_disposals_tenant_id_company_id_accounting_book_1",
                table: "fixed_asset_disposals",
                columns: new[]
                {
                    "tenant_id",
                    "company_id",
                    "accounting_book_id",
                    "fixed_asset_id"
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_disposals_disposal_costs",
                table: "fixed_asset_disposals",
                sql: "disposal_costs >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_fixed_asset_disposals_percentage",
                table: "fixed_asset_disposals",
                sql: """
                    (disposal_scope = 1 AND disposal_percentage = 100)
                    OR
                    (disposal_scope = 2 AND disposal_percentage > 0 AND disposal_percentage < 100)
                    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_disposals_tenant_id_company_id_accounting_book_1",
                table: "fixed_asset_disposals");

            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_disposals_disposal_costs",
                table: "fixed_asset_disposals");

            migrationBuilder.DropCheckConstraint(
                name: "ck_fixed_asset_disposals_percentage",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "approved_at_utc",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "disposal_costs",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "disposal_percentage",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "disposal_scope",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "rejected_at_utc",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "rejection_reason",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "status",
                table: "fixed_asset_disposals");

            migrationBuilder.DropColumn(
                name: "submitted_at_utc",
                table: "fixed_asset_disposals");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_disposals_tenant_id_company_id_accounting_book_1",
                table: "fixed_asset_disposals",
                columns: new[]
                {
                    "tenant_id",
                    "company_id",
                    "accounting_book_id",
                    "fixed_asset_id"
                },
                unique: true);
        }
    }
}
