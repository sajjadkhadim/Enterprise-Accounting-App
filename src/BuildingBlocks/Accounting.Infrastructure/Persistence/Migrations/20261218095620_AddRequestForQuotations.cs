using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestForQuotations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "request_for_quotations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rfq_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    rfq_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    submission_deadline_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    published_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_request_for_quotations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "request_for_quotation_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    line_number = table.Column<int>(type: "integer", nullable: false),
                    item_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    item_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    requested_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    unit_of_measure = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    required_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    specifications = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    request_for_quotation_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_request_for_quotation_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_request_for_quotation_lines_request_for_quotations_request_",
                        column: x => x.request_for_quotation_id,
                        principalTable: "request_for_quotations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_request_for_quotation_lines_request_for_quotation_id_line_n",
                table: "request_for_quotation_lines",
                columns: new[] { "request_for_quotation_id", "line_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_request_for_quotations_tenant_id_company_id_rfq_number",
                table: "request_for_quotations",
                columns: new[] { "tenant_id", "company_id", "rfq_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "request_for_quotation_lines");

            migrationBuilder.DropTable(
                name: "request_for_quotations");
        }
    }
}
