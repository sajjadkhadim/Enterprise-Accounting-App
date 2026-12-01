using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateForecastAdjustmentAuditLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_forecast_adjustment_tenant_id_company_id_accounting_book_id",
                table: "forecast_adjustments",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" });

            migrationBuilder.CreateTable(
                name: "forecast_adjustment_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    forecast_adjustment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    adjustment_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    action = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    previous_status = table.Column<int>(type: "integer", nullable: false),
                    new_status = table.Column<int>(type: "integer", nullable: false),
                    performed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    performed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    comments = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_forecast_adjustment_audit_logs", x => x.id);
                    table.CheckConstraint("ck_forecast_adjustment_audit_logs_action", "length(action) > 0");
                    table.CheckConstraint("ck_forecast_adjustment_audit_logs_new_status", "new_status > 0");
                    table.CheckConstraint("ck_forecast_adjustment_audit_logs_previous_status", "previous_status > 0");
                    table.ForeignKey(
                        name: "fk_forecast_adjustment_audit_logs_forecast_adjustment_tenant_i",
                        columns: x => new { x.tenant_id, x.company_id, x.accounting_book_id, x.forecast_adjustment_id },
                        principalTable: "forecast_adjustments",
                        principalColumns: new[] { "tenant_id", "company_id", "accounting_book_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_forecast_adjustment_audit_logs_tenant_id_company_id_account",
                table: "forecast_adjustment_audit_logs",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "forecast_adjustment_id" });

            migrationBuilder.CreateIndex(
                name: "ix_forecast_adjustment_audit_logs_tenant_id_company_id_forecas",
                table: "forecast_adjustment_audit_logs",
                columns: new[] { "tenant_id", "company_id", "forecast_adjustment_id", "performed_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_forecast_adjustment_audit_logs_tenant_id_company_id_perform",
                table: "forecast_adjustment_audit_logs",
                columns: new[] { "tenant_id", "company_id", "performed_by_user_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "forecast_adjustment_audit_logs");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_forecast_adjustment_tenant_id_company_id_accounting_book_id",
                table: "forecast_adjustments");
        }
    }
}
