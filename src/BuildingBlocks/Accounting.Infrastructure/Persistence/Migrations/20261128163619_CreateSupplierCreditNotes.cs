using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateSupplierCreditNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "supplier_credit_notes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    credit_note_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    supplier_reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    credit_note_date = table.Column<DateOnly>(type: "date", nullable: false),
                    currency_code = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_credit_notes", x => x.id);
                    table.CheckConstraint("ck_supplier_credit_notes_credit_note_number", "length(trim(credit_note_number)) > 0");
                    table.CheckConstraint("ck_supplier_credit_notes_currency_code", "char_length(currency_code) = 3");
                });

            migrationBuilder.CreateTable(
                name: "supplier_credit_note_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_credit_note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    tax_rate = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_credit_note_lines", x => x.id);
                    table.CheckConstraint("ck_supplier_credit_note_lines_quantity", "quantity > 0");
                    table.CheckConstraint("ck_supplier_credit_note_lines_tax_rate", "tax_rate >= 0 AND tax_rate <= 100");
                    table.CheckConstraint("ck_supplier_credit_note_lines_unit_price", "unit_price > 0");
                    table.ForeignKey(
                        name: "fk_supplier_credit_note_lines_supplier_credit_notes_supplier_c",
                        column: x => x.supplier_credit_note_id,
                        principalTable: "supplier_credit_notes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_note_lines_account_id",
                table: "supplier_credit_note_lines",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_note_lines_supplier_credit_note_id",
                table: "supplier_credit_note_lines",
                column: "supplier_credit_note_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_notes_tenant_id_accounting_book_id_status",
                table: "supplier_credit_notes",
                columns: new[] { "tenant_id", "accounting_book_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_notes_tenant_id_company_id_credit_note_numb",
                table: "supplier_credit_notes",
                columns: new[] { "tenant_id", "company_id", "credit_note_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_notes_tenant_id_company_id_supplier_id_cred",
                table: "supplier_credit_notes",
                columns: new[] { "tenant_id", "company_id", "supplier_id", "credit_note_date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "supplier_credit_note_lines");

            migrationBuilder.DropTable(
                name: "supplier_credit_notes");
        }
    }
}
