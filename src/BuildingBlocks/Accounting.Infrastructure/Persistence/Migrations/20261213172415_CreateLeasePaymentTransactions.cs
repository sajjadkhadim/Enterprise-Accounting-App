using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateLeasePaymentTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_lease_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_lease_history", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_lease_modifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: false),
                    modification_type = table.Column<int>(type: "integer", nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    liability_before = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    liability_after = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    right_of_use_asset_adjustment = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    modification_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_lease_modifications", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_asset_leases",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_asset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lease_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    lessor_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    classification = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    commencement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    payment_frequency = table.Column<int>(type: "integer", nullable: false),
                    payment_timing = table.Column<int>(type: "integer", nullable: false),
                    periodic_payment = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    discount_rate = table.Column<decimal>(type: "numeric(12,8)", precision: 12, scale: 8, nullable: false),
                    discount_rate_type = table.Column<int>(type: "integer", nullable: false),
                    payment_count = table.Column<int>(type: "integer", nullable: false),
                    initial_direct_costs = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    lease_incentives = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    initial_restoration_cost = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    has_purchase_option = table.Column<bool>(type: "boolean", nullable: false),
                    purchase_option_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    reasonably_certain_to_exercise_purchase_option = table.Column<bool>(type: "boolean", nullable: false),
                    has_termination_option = table.Column<bool>(type: "boolean", nullable: false),
                    termination_option_date = table.Column<DateOnly>(type: "date", nullable: true),
                    reasonably_certain_not_to_terminate = table.Column<bool>(type: "boolean", nullable: false),
                    is_short_term_exemption_applied = table.Column<bool>(type: "boolean", nullable: false),
                    is_low_value_exemption_applied = table.Column<bool>(type: "boolean", nullable: false),
                    initial_lease_liability = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    initial_right_of_use_asset = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    lease_liability_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    right_of_use_asset_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    depreciation_expense_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    interest_expense_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    submitted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    activated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    terminated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    termination_reason = table.Column<int>(type: "integer", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_leases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lease_liability_transactions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_type = table.Column<int>(type: "integer", nullable: false),
                    transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    liability_before = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    liability_after = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lease_liability_transactions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lease_payment_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_number = table.Column<int>(type: "integer", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    opening_liability = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    payment_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    interest_expense = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    principal_payment = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    closing_liability = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    amount_paid = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    paid_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lease_payment_schedules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lease_payment_transactions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lease_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_schedule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    payment_reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lease_payment_transactions", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_lease_history_tenant_id_company_id_accounting_b",
                table: "fixed_asset_lease_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "lease_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_lease_modifications_journal_entry_id",
                table: "fixed_asset_lease_modifications",
                column: "journal_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_lease_modifications_tenant_id_company_id_accoun",
                table: "fixed_asset_lease_modifications",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "lease_id", "modification_date" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_leases_tenant_id_company_id_accounting_book_id_",
                table: "fixed_asset_leases",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "fixed_asset_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_leases_tenant_id_company_id_accounting_book_id_1",
                table: "fixed_asset_leases",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_leases_tenant_id_lease_number",
                table: "fixed_asset_leases",
                columns: new[] { "tenant_id", "lease_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lease_liability_transactions_journal_entry_id",
                table: "lease_liability_transactions",
                column: "journal_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_lease_liability_transactions_tenant_id_company_id_accountin",
                table: "lease_liability_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "lease_id", "transaction_date" });

            migrationBuilder.CreateIndex(
                name: "ix_lease_payment_schedules_tenant_id_company_id_accounting_boo",
                table: "lease_payment_schedules",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "due_date", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_lease_payment_schedules_tenant_id_company_id_accounting_boo1",
                table: "lease_payment_schedules",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "lease_id", "period_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lease_payment_transactions_tenant_id_company_id_accounting_",
                table: "lease_payment_transactions",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "lease_id", "payment_date" });

            migrationBuilder.CreateIndex(
                name: "ix_lease_payment_transactions_tenant_id_payment_schedule_id",
                table: "lease_payment_transactions",
                columns: new[] { "tenant_id", "payment_schedule_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_lease_history");

            migrationBuilder.DropTable(
                name: "fixed_asset_lease_modifications");

            migrationBuilder.DropTable(
                name: "fixed_asset_leases");

            migrationBuilder.DropTable(
                name: "lease_liability_transactions");

            migrationBuilder.DropTable(
                name: "lease_payment_schedules");

            migrationBuilder.DropTable(
                name: "lease_payment_transactions");
        }
    }
}
