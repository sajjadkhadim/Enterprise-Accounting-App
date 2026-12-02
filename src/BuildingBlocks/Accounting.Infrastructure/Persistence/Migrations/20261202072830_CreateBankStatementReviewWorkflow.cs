using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateBankStatementReviewWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bank_statement_review_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<int>(type: "integer", nullable: false),
                    previous_reviewer_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    new_reviewer_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_statement_review_history", x => x.id);
                    table.CheckConstraint("ck_bank_statement_review_history_action", "action IN (1, 2, 3, 4)");
                    table.CheckConstraint("ck_bank_statement_review_history_reason_length", "reason IS NULL OR length(reason) <= 500");
                    table.ForeignKey(
                        name: "fk_bank_statement_review_history_bank_statements_tenant_id_com",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.bank_statement_id },
                        principalTable: "bank_statements",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bank_statement_reviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_reviewer_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    submitted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    submitted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    reviewed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reviewed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rejection_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_statement_reviews", x => x.id);
                    table.CheckConstraint("ck_bank_statement_reviews_rejection_reason", "(status <> 4 AND rejection_reason IS NULL)\r\nOR\r\n(status = 4 AND rejection_reason IS NOT NULL\r\n    AND length(trim(rejection_reason)) > 0)");
                    table.ForeignKey(
                        name: "fk_bank_statement_reviews_bank_statements_tenant_id_company_id",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.bank_statement_id },
                        principalTable: "bank_statements",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_review_history_tenant_id_company_id_accounti",
                table: "bank_statement_review_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "action", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_review_history_tenant_id_company_id_accounti1",
                table: "bank_statement_review_history",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_statement_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_reviews_tenant_id_company_id_accounting_book",
                table: "bank_statement_reviews",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "bank_statement_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bank_statement_reviews_tenant_id_company_id_accounting_book1",
                table: "bank_statement_reviews",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "status", "assigned_reviewer_user_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bank_statement_review_history");

            migrationBuilder.DropTable(
                name: "bank_statement_reviews");
        }
    }
}
