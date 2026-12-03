using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetRevaluationBalances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "accumulated_impairment",
                table: "fixed_assets",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "revaluation_adjustment",
                table: "fixed_assets",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "revaluation_surplus_balance",
                table: "fixed_assets",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "fixed_asset_revaluation_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    revaluation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<int>(type: "integer", nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    previous_carrying_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    new_carrying_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_revaluation_audit_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_revaluation_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revaluation_surplus_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revaluation_deficit_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    impairment_loss_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    impairment_reversal_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_revaluation_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_revaluations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reference_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    revaluation_type = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    revaluation_date = table.Column<DateOnly>(type: "date", nullable: false),
                    previous_carrying_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    new_carrying_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    adjustment_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    valuation_method = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    valuation_reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reversal_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    reversed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_revaluations", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_revaluations_adjustment", "\"adjustment_amount\" = \"new_carrying_value\" - \"previous_carrying_value\"");
                    table.CheckConstraint("ck_fixed_asset_revaluations_new_value", "\"new_carrying_value\" >= 0");
                    table.CheckConstraint("ck_fixed_asset_revaluations_previous_value", "\"previous_carrying_value\" >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_revaluation_audit_logs_tenant_id_performed_by_u",
                table: "fixed_asset_revaluation_audit_logs",
                columns: new[] { "tenant_id", "performed_by_user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_revaluation_audit_logs_tenant_id_revaluation_id",
                table: "fixed_asset_revaluation_audit_logs",
                columns: new[] { "tenant_id", "revaluation_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_revaluation_settings_tenant_id_accounting_book_",
                table: "fixed_asset_revaluation_settings",
                columns: new[] { "tenant_id", "accounting_book_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_revaluation_settings_tenant_id_company_id_accou",
                table: "fixed_asset_revaluation_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_revaluations_tenant_id_company_id_accounting_bo",
                table: "fixed_asset_revaluations",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "reference_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_revaluations_tenant_id_company_id_accounting_bo1",
                table: "fixed_asset_revaluations",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id", "revaluation_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_revaluations_tenant_id_status",
                table: "fixed_asset_revaluations",
                columns: new[] { "tenant_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_revaluation_audit_logs");

            migrationBuilder.DropTable(
                name: "fixed_asset_revaluation_settings");

            migrationBuilder.DropTable(
                name: "fixed_asset_revaluations");

            migrationBuilder.DropColumn(
                name: "accumulated_impairment",
                table: "fixed_assets");

            migrationBuilder.DropColumn(
                name: "revaluation_adjustment",
                table: "fixed_assets");

            migrationBuilder.DropColumn(
                name: "revaluation_surplus_balance",
                table: "fixed_assets");
        }
    }
}
