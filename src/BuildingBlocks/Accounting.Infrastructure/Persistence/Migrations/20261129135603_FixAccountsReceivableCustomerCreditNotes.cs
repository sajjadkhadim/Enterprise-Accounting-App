using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixAccountsReceivableCustomerCreditNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customer_credit_notes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    credit_note_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    customer_reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    credit_note_date = table.Column<DateOnly>(type: "date", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_credit_notes", x => x.id);
                    table.CheckConstraint("ck_customer_credit_notes_credit_note_number", "length(trim(credit_note_number)) > 0");
                });

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_notes_journal_entry_id",
                table: "customer_credit_notes",
                column: "journal_entry_id",
                unique: true,
                filter: "journal_entry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_notes_tenant_id_accounting_book_id_status",
                table: "customer_credit_notes",
                columns: new[] { "tenant_id", "accounting_book_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_notes_tenant_id_company_id_credit_note_numb",
                table: "customer_credit_notes",
                columns: new[] { "tenant_id", "company_id", "credit_note_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_notes_tenant_id_company_id_customer_id_cred",
                table: "customer_credit_notes",
                columns: new[] { "tenant_id", "company_id", "customer_id", "credit_note_date" });

            migrationBuilder.AddForeignKey(
                name: "fk_customer_credit_note_applications_customer_credit_note_cust",
                table: "customer_credit_note_applications",
                column: "customer_credit_note_id",
                principalTable: "customer_credit_notes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_customer_credit_note_lines_customer_credit_notes_customer_c",
                table: "customer_credit_note_lines",
                column: "customer_credit_note_id",
                principalTable: "customer_credit_notes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_customer_credit_note_applications_customer_credit_note_cust",
                table: "customer_credit_note_applications");

            migrationBuilder.DropForeignKey(
                name: "fk_customer_credit_note_lines_customer_credit_notes_customer_c",
                table: "customer_credit_note_lines");

            migrationBuilder.DropTable(
                name: "customer_credit_notes");
        }
    }
}
