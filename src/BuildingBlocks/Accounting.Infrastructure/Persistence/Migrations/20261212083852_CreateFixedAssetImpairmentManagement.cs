using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetImpairmentManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_impairments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    impairment_type = table.Column<int>(type: "integer", nullable: false),
                    assessment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    carrying_amount_before = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    recoverable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    impairment_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rejection_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    submitted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rejected_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_impairments", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_impairments_carrying_amount", "carrying_amount_before > 0");
                    table.CheckConstraint("ck_fixed_asset_impairments_impairment_amount", "impairment_amount >= 0");
                    table.CheckConstraint("ck_fixed_asset_impairments_recoverable_amount", "recoverable_amount >= 0");
                    table.ForeignKey(
                        name: "fk_fixed_asset_impairments_fixed_assets_fixed_asset_id",
                        column: x => x.fixed_asset_id,
                        principalTable: "fixed_assets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_impairment_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    impairment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_impairment_history", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_impairment_history_fixed_asset_impairments_impa",
                        column: x => x.impairment_id,
                        principalTable: "fixed_asset_impairments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_impairment_history_impairment_id",
                table: "fixed_asset_impairment_history",
                column: "impairment_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_impairment_history_tenant_id_company_id_account",
                table: "fixed_asset_impairment_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "impairment_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_impairments_fixed_asset_id",
                table: "fixed_asset_impairments",
                column: "fixed_asset_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_impairments_tenant_id_company_id_accounting_boo",
                table: "fixed_asset_impairments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_impairments_tenant_id_company_id_accounting_boo1",
                table: "fixed_asset_impairments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_impairment_history");

            migrationBuilder.DropTable(
                name: "fixed_asset_impairments");
        }
    }
}
