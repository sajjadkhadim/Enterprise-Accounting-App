using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetInsuranceManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    insurance_coverage_id = table.Column<Guid>(type: "uuid", nullable: true),
                    insurance_claim_id = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("pk_fixed_asset_insurance_audit_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    policy_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    insurer_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    insurer_contact = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    coverage_type = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    policy_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    policy_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    coverage_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    premium_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_insurance_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_claims",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    claim_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    incident_date = table.Column<DateOnly>(type: "date", nullable: false),
                    claim_date = table.Column<DateOnly>(type: "date", nullable: false),
                    incident_description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    claimed_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    approved_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    settled_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    insurer_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    resolution_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    settled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_insurance_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_insurance_claims_fixed_asset_insurance_policy_i",
                        column: x => x.insurance_policy_id,
                        principalTable: "fixed_asset_insurance_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_coverages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insured_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_insurance_coverages", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_insurance_coverages_fixed_asset_insurance_polic",
                        column: x => x.insurance_policy_id,
                        principalTable: "fixed_asset_insurance_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_insurance_premium_payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    insurance_policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    payment_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_insurance_premium_payments", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixed_asset_insurance_premium_payments_fixed_asset_insuranc",
                        column: x => x.insurance_policy_id,
                        principalTable: "fixed_asset_insurance_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_audit_logs_tenant_id_company_id_accou",
                table: "fixed_asset_insurance_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_audit_logs_tenant_id_company_id_accou1",
                table: "fixed_asset_insurance_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "insurance_claim_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_audit_logs_tenant_id_company_id_accou2",
                table: "fixed_asset_insurance_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "insurance_policy_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_claims_insurance_policy_id",
                table: "fixed_asset_insurance_claims",
                column: "insurance_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin",
                table: "fixed_asset_insurance_claims",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "claim_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin1",
                table: "fixed_asset_insurance_claims",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id", "incident_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin2",
                table: "fixed_asset_insurance_claims",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "insurance_policy_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_coverages_insurance_policy_id",
                table: "fixed_asset_insurance_coverages",
                column: "insurance_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_coverages_tenant_id_company_id_accoun",
                table: "fixed_asset_insurance_coverages",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_coverages_tenant_id_company_id_accoun1",
                table: "fixed_asset_insurance_coverages",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "insurance_policy_id", "fixed_asset_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_policies_tenant_id_company_id_account",
                table: "fixed_asset_insurance_policies",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "policy_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_policies_tenant_id_company_id_account1",
                table: "fixed_asset_insurance_policies",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "policy_start_date", "policy_end_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_policies_tenant_id_company_id_account2",
                table: "fixed_asset_insurance_policies",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status", "policy_end_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_premium_payments_insurance_policy_id",
                table: "fixed_asset_insurance_premium_payments",
                column: "insurance_policy_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_premium_payments_tenant_id_company_id",
                table: "fixed_asset_insurance_premium_payments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "journal_entry_id" },
                unique: true,
                filter: "journal_entry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_premium_payments_tenant_id_company_id1",
                table: "fixed_asset_insurance_premium_payments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "insurance_policy_id", "payment_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_audit_logs");

            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_claims");

            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_coverages");

            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_premium_payments");

            migrationBuilder.DropTable(
                name: "fixed_asset_insurance_policies");
        }
    }
}
