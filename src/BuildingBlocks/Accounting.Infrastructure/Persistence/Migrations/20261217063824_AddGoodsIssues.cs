using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGoodsIssues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "goods_issues",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issue_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issue_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    issue_reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    posted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_goods_issues", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "goods_issue_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    goods_issue_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouse_location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    issued_quantity = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    unit_cost = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    line_total = table.Column<decimal>(type: "numeric(20,6)", precision: 20, scale: 6, nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_goods_issue_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_goods_issue_lines_goods_issues_goods_issue_id",
                        column: x => x.goods_issue_id,
                        principalTable: "goods_issues",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_goods_issue_lines_goods_issue_id",
                table: "goods_issue_lines",
                column: "goods_issue_id");

            migrationBuilder.CreateIndex(
                name: "ix_goods_issue_lines_tenant_id_company_id_goods_issue_id",
                table: "goods_issue_lines",
                columns: new[] { "tenant_id", "company_id", "goods_issue_id" });

            migrationBuilder.CreateIndex(
                name: "ix_goods_issue_lines_tenant_id_company_id_inventory_item_id_wa",
                table: "goods_issue_lines",
                columns: new[] { "tenant_id", "company_id", "inventory_item_id", "warehouse_id" });

            migrationBuilder.CreateIndex(
                name: "ix_goods_issues_tenant_id_company_id_issue_number",
                table: "goods_issues",
                columns: new[] { "tenant_id", "company_id", "issue_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_goods_issues_tenant_id_company_id_warehouse_id_issue_date_u",
                table: "goods_issues",
                columns: new[] { "tenant_id", "company_id", "warehouse_id", "issue_date_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "goods_issue_lines");

            migrationBuilder.DropTable(
                name: "goods_issues");
        }
    }
}
