using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCashAccountToLeasePaymentTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "cash_account_id",
                table: "lease_payment_transactions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "ix_lease_payment_transactions_payment_schedule_id",
                table: "lease_payment_transactions",
                column: "payment_schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_lease_payment_transactions_tenant_id_cash_account_id",
                table: "lease_payment_transactions",
                columns: new[] { "tenant_id", "cash_account_id" });

            migrationBuilder.AddForeignKey(
                name: "fk_lease_payment_transactions_lease_payment_schedules_payment_",
                table: "lease_payment_transactions",
                column: "payment_schedule_id",
                principalTable: "lease_payment_schedules",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_lease_payment_transactions_lease_payment_schedules_payment_",
                table: "lease_payment_transactions");

            migrationBuilder.DropIndex(
                name: "ix_lease_payment_transactions_payment_schedule_id",
                table: "lease_payment_transactions");

            migrationBuilder.DropIndex(
                name: "ix_lease_payment_transactions_tenant_id_cash_account_id",
                table: "lease_payment_transactions");

            migrationBuilder.DropColumn(
                name: "cash_account_id",
                table: "lease_payment_transactions");
        }
    }
}
