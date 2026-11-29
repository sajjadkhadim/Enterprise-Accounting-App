using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAccountsReceivableCustomerCreditNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customer_credit_note_applications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_credit_note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_invoice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    applied_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_credit_note_applications", x => x.id);
                    table.CheckConstraint("ck_customer_credit_note_applications_amount", "amount > 0");
                });

            migrationBuilder.CreateTable(
                name: "customer_credit_note_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_credit_note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    tax_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_customer_credit_note_lines", x => x.id);
                    table.CheckConstraint("ck_customer_credit_note_lines_quantity", "quantity > 0");
                    table.CheckConstraint("ck_customer_credit_note_lines_tax_rate", "tax_rate >= 0 AND tax_rate <= 100");
                    table.CheckConstraint("ck_customer_credit_note_lines_unit_price", "unit_price > 0");
                });

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_note_applications_customer_credit_note_id",
                table: "customer_credit_note_applications",
                column: "customer_credit_note_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_note_applications_customer_credit_note_id_c",
                table: "customer_credit_note_applications",
                columns: new[] { "customer_credit_note_id", "customer_invoice_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_note_applications_customer_invoice_id",
                table: "customer_credit_note_applications",
                column: "customer_invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_note_lines_account_id",
                table: "customer_credit_note_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_customer_credit_note_lines_customer_credit_note_id",
                table: "customer_credit_note_lines",
                column: "customer_credit_note_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "customer_credit_note_applications");

            migrationBuilder.DropTable(
                name: "customer_credit_note_lines");
        }
    }
}
