using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateSupplierCreditNoteApplications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "supplier_credit_note_applications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_credit_note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    applied_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_credit_note_applications", x => x.id);
                    table.CheckConstraint("ck_supplier_credit_note_applications_amount", "amount > 0");
                    table.ForeignKey(
                        name: "fk_supplier_credit_note_applications_supplier_bills_supplier_b",
                        column: x => x.supplier_bill_id,
                        principalTable: "supplier_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_supplier_credit_note_applications_supplier_credit_notes_sup",
                        column: x => x.supplier_credit_note_id,
                        principalTable: "supplier_credit_notes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_note_applications_supplier_bill_id",
                table: "supplier_credit_note_applications",
                column: "supplier_bill_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_note_applications_supplier_credit_note_id",
                table: "supplier_credit_note_applications",
                column: "supplier_credit_note_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_note_applications_tenant_id_supplier_bill_id",
                table: "supplier_credit_note_applications",
                columns: new[] { "tenant_id", "supplier_bill_id" });

            migrationBuilder.CreateIndex(
                name: "ix_supplier_credit_note_applications_tenant_id_supplier_credit",
                table: "supplier_credit_note_applications",
                columns: new[] { "tenant_id", "supplier_credit_note_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "supplier_credit_note_applications");
        }
    }
}
