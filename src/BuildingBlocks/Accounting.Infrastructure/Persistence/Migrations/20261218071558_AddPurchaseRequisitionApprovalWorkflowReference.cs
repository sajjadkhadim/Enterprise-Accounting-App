using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseRequisitionApprovalWorkflowReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "approval_workflow_id",
                table: "purchase_requisitions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_purchase_requisitions_tenant_id_approval_workflow_id",
                table: "purchase_requisitions",
                columns: new[] { "tenant_id", "approval_workflow_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_purchase_requisitions_tenant_id_approval_workflow_id",
                table: "purchase_requisitions");

            migrationBuilder.DropColumn(
                name: "approval_workflow_id",
                table: "purchase_requisitions");
        }
    }
}
