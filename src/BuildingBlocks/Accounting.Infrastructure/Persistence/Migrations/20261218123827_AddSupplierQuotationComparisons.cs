using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierQuotationComparisons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "supplier_quotation_comparisons",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    request_for_quotation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    comparison_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    comparison_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    selected_quotation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    completed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_quotation_comparisons", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "supplier_quotation_comparison_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_quotation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_id = table.Column<Guid>(type: "uuid", nullable: false),
                    supplier_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    quotation_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_discount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_tax = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    grand_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    valid_until_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payment_terms = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    delivery_terms = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    delivery_lead_time_days = table.Column<int>(type: "integer", nullable: true),
                    evaluation_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    is_recommended = table.Column<bool>(type: "boolean", nullable: false),
                    supplier_quotation_comparison_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_supplier_quotation_comparison_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_supplier_quotation_comparison_lines_supplier_quotation_comp",
                        column: x => x.supplier_quotation_comparison_id,
                        principalTable: "supplier_quotation_comparisons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_supplier_quotation_comparison_lines_supplier_id",
                table: "supplier_quotation_comparison_lines",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_quotation_comparison_lines_supplier_quotation_comp",
                table: "supplier_quotation_comparison_lines",
                columns: new[] { "supplier_quotation_comparison_id", "supplier_quotation_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_quotation_comparison_lines_supplier_quotation_id",
                table: "supplier_quotation_comparison_lines",
                column: "supplier_quotation_id");

            migrationBuilder.CreateIndex(
                name: "ix_supplier_quotation_comparisons_tenant_id_company_id_compari",
                table: "supplier_quotation_comparisons",
                columns: new[] { "tenant_id", "company_id", "comparison_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_supplier_quotation_comparisons_tenant_id_company_id_request",
                table: "supplier_quotation_comparisons",
                columns: new[] { "tenant_id", "company_id", "request_for_quotation_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "supplier_quotation_comparison_lines");

            migrationBuilder.DropTable(
                name: "supplier_quotation_comparisons");
        }
    }
}
