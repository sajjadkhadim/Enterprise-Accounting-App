using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAccountsReceivableSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "accounts_receivable_settings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receivable_control_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    output_vat_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_accounts_receivable_settings", x => x.id);
                    table.CheckConstraint("ck_ar_settings_different_accounts", "output_vat_account_id IS NULL OR receivable_control_account_id <> output_vat_account_id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_accounts_receivable_settings_tenant_id_company_id_accountin",
                table: "accounts_receivable_settings",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_accounts_receivable_settings_tenant_id_output_vat_account_id",
                table: "accounts_receivable_settings",
                columns: new[] { "tenant_id", "output_vat_account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_accounts_receivable_settings_tenant_id_receivable_control_a",
                table: "accounts_receivable_settings",
                columns: new[] { "tenant_id", "receivable_control_account_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "accounts_receivable_settings");
        }
    }
}
