using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixPurchaseReturnRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "purchase_returns",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    goods_receipt_id = table.Column<Guid>(type: "uuid", nullable: false),
                    return_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    return_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    posted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    posted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    supplier_credit_note_id = table.Column<Guid>(type: "uuid", nullable: true),
                    journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_returns", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_purchase_return_lines_purchase_return_id",
                table: "purchase_return_lines",
                column: "purchase_return_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_returns_tenant_id_company_id_goods_receipt_id",
                table: "purchase_returns",
                columns: new[] { "tenant_id", "company_id", "goods_receipt_id" });

            migrationBuilder.CreateIndex(
                name: "ix_purchase_returns_tenant_id_company_id_return_number",
                table: "purchase_returns",
                columns: new[] { "tenant_id", "company_id", "return_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_purchase_returns_tenant_id_company_id_warehouse_id_return_d",
                table: "purchase_returns",
                columns: new[] { "tenant_id", "company_id", "warehouse_id", "return_date_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_purchase_returns_tenant_id_journal_entry_id",
                table: "purchase_returns",
                columns: new[] { "tenant_id", "journal_entry_id" });

            migrationBuilder.CreateIndex(
                name: "ix_purchase_returns_tenant_id_supplier_credit_note_id",
                table: "purchase_returns",
                columns: new[] { "tenant_id", "supplier_credit_note_id" });

            migrationBuilder.AddForeignKey(
                name: "fk_purchase_return_lines_purchase_returns_purchase_return_id",
                table: "purchase_return_lines",
                column: "purchase_return_id",
                principalTable: "purchase_returns",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_purchase_return_lines_purchase_returns_purchase_return_id",
                table: "purchase_return_lines");

            migrationBuilder.DropTable(
                name: "purchase_returns");

            migrationBuilder.DropIndex(
                name: "ix_purchase_return_lines_purchase_return_id",
                table: "purchase_return_lines");
        }
    }
}
