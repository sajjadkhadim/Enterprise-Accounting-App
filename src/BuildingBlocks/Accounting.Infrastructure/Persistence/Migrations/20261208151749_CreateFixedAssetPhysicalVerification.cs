using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetPhysicalVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_depreciation_variance_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warning_threshold_percentage = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    critical_threshold_percentage = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    warning_threshold_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    critical_threshold_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_depreciation_variance_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_physical_verification_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    verification_id = table.Column<Guid>(type: "uuid", nullable: false),
                    verification_item_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action = table.Column<int>(type: "integer", nullable: false),
                    previous_value = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    new_value = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_physical_verification_audit_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_physical_verifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reference_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    verification_date = table.Column<DateOnly>(type: "date", nullable: false),
                    completion_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    completed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    completed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_physical_verifications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_physical_verification_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    verification_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: true),
                    asset_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    asset_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    expected_location = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    actual_location = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    result = table.Column<int>(type: "integer", nullable: false),
                    condition_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    verification_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    verified_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    verified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_physical_verification_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_physical_verification_items_fixed_asset_physica",
                        column: x => x.verification_id,
                        principalTable: "fixed_asset_physical_verifications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ux_fixed_asset_depreciation_variance_settings_scope",
                table: "fixed_asset_depreciation_variance_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_physical_verification_audit_logs_tenant_id_comp",
                table: "fixed_asset_physical_verification_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "verification_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_physical_verification_audit_logs_tenant_id_veri",
                table: "fixed_asset_physical_verification_audit_logs",
                columns: new[] { "tenant_id", "verification_item_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_physical_verification_items_result",
                table: "fixed_asset_physical_verification_items",
                columns: new[] { "tenant_id", "verification_id", "result" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_physical_verification_items_verification_id",
                table: "fixed_asset_physical_verification_items",
                column: "verification_id");

            migrationBuilder.CreateIndex(
                name: "ux_fixed_asset_physical_verification_items_asset",
                table: "fixed_asset_physical_verification_items",
                columns: new[] { "tenant_id", "verification_id", "fixed_asset_id" },
                unique: true,
                filter: "fixed_asset_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_physical_verifications_status",
                table: "fixed_asset_physical_verifications",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ux_fixed_asset_physical_verifications_reference",
                table: "fixed_asset_physical_verifications",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "reference_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_depreciation_variance_settings");

            migrationBuilder.DropTable(
                name: "fixed_asset_physical_verification_audit_logs");

            migrationBuilder.DropTable(
                name: "fixed_asset_physical_verification_items");

            migrationBuilder.DropTable(
                name: "fixed_asset_physical_verifications");
        }
    }
}
