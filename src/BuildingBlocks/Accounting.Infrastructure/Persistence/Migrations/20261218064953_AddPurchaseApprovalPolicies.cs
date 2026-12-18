using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseApprovalPolicies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "approval_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    policy_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    document_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approval_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "approval_policy_steps",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    step_number = table.Column<int>(type: "integer", nullable: false),
                    assigned_approver_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approval_policy_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approval_policy_steps", x => x.id);
                    table.ForeignKey(
                        name: "fk_approval_policy_steps_approval_policies_approval_policy_id",
                        column: x => x.approval_policy_id,
                        principalTable: "approval_policies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_approval_policies_tenant_id_company_id_document_type",
                table: "approval_policies",
                columns: new[] { "tenant_id", "company_id", "document_type" });

            migrationBuilder.CreateIndex(
                name: "ix_approval_policy_steps_approval_policy_id_assigned_approver_",
                table: "approval_policy_steps",
                columns: new[] { "approval_policy_id", "assigned_approver_user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_approval_policy_steps_approval_policy_id_step_number",
                table: "approval_policy_steps",
                columns: new[] { "approval_policy_id", "step_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_policy_steps");

            migrationBuilder.DropTable(
                name: "approval_policies");
        }
    }
}
