using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetRetirementManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_retirements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason = table.Column<int>(type: "integer", nullable: false),
                    retirement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    decommissioning_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    evidence_reference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    evidence_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    rejection_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    submitted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rejected_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_retirements", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_retirements_decommissioning_cost", "decommissioning_cost >= 0");
                    table.ForeignKey(
                        name: "fk_fixed_asset_retirements_fixed_assets_fixed_asset_id",
                        column: x => x.fixed_asset_id,
                        principalTable: "fixed_assets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_retirements_fixed_asset_id",
                table: "fixed_asset_retirements",
                column: "fixed_asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_retirements_tenant_id_company_id_accounting_boo",
                table: "fixed_asset_retirements",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_retirements_tenant_id_company_id_accounting_boo1",
                table: "fixed_asset_retirements",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_retirements");
        }
    }
}
