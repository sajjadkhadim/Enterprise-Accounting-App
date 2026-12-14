using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetImpairmentAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_impairment_accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    impairment_loss_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accumulated_impairment_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    impairment_reversal_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_impairment_accounts", x => x.id);
                    table.CheckConstraint("ck_fixed_asset_impairment_accounts_distinct_accounts", "impairment_loss_account_id <> accumulated_impairment_account_id\r\nAND impairment_loss_account_id <> impairment_reversal_account_id\r\nAND accumulated_impairment_account_id <> impairment_reversal_account_id");
                });

            migrationBuilder.CreateIndex(
                name: "ux_fixed_asset_impairment_accounts_scope",
                table: "fixed_asset_impairment_accounts",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_impairment_accounts");
        }
    }
}
