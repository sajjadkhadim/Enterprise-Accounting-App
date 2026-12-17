using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryGlAccountMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "inventory_gl_account_mappings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_asset_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cost_of_goods_sold_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    goods_received_not_invoiced_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_adjustment_gain_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    inventory_adjustment_loss_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    opening_balance_clearing_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_gl_account_mappings", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_gl_account_mappings_tenant_id_company_id_accounti",
                table: "inventory_gl_account_mappings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inventory_gl_account_mappings");
        }
    }
}
