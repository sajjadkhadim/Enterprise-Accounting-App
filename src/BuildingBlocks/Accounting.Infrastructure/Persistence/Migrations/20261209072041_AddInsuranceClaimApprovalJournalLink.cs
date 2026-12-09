using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInsuranceClaimApprovalJournalLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin2",
                table: "fixed_asset_insurance_claims",
                newName: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin3");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin1",
                table: "fixed_asset_insurance_claims",
                newName: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin2");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin",
                table: "fixed_asset_insurance_claims",
                newName: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin1");

            migrationBuilder.AddColumn<Guid>(
                name: "approval_journal_entry_id",
                table: "fixed_asset_insurance_claims",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin",
                table: "fixed_asset_insurance_claims",
                columns: new[] { "tenant_id", "company_id", "accounting_book_id", "approval_journal_entry_id" },
                unique: true,
                filter: "approval_journal_entry_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin",
                table: "fixed_asset_insurance_claims");

            migrationBuilder.DropColumn(
                name: "approval_journal_entry_id",
                table: "fixed_asset_insurance_claims");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin3",
                table: "fixed_asset_insurance_claims",
                newName: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin2");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin2",
                table: "fixed_asset_insurance_claims",
                newName: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin1");

            migrationBuilder.RenameIndex(
                name: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin1",
                table: "fixed_asset_insurance_claims",
                newName: "ix_fixed_asset_insurance_claims_tenant_id_company_id_accountin");
        }
    }
}
