using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedAssetTransferAuditLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fixed_asset_transfer_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transfer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<int>(type: "integer", nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    previous_company_id = table.Column<Guid>(type: "uuid", nullable: true),
                    new_company_id = table.Column<Guid>(type: "uuid", nullable: true),
                    previous_accounting_book_id = table.Column<Guid>(type: "uuid", nullable: true),
                    new_accounting_book_id = table.Column<Guid>(type: "uuid", nullable: true),
                    previous_category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    new_category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    destination_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_reversal_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    destination_reversal_journal_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixed_asset_transfer_audit_logs", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_transfer_audit_logs_tenant_id_performed_by_user",
                table: "fixed_asset_transfer_audit_logs",
                columns: new[] { "tenant_id", "performed_by_user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_transfer_audit_logs_tenant_id_transfer_id_perfo",
                table: "fixed_asset_transfer_audit_logs",
                columns: new[] { "tenant_id", "transfer_id", "performed_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_asset_transfer_audit_logs");
        }
    }
}
