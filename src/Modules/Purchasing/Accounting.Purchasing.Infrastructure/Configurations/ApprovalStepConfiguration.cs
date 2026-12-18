
using Accounting.Purchasing.Domain.Approvals.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Approvals.Configurations;

public sealed class ApprovalStepConfiguration
    : IEntityTypeConfiguration<ApprovalStep>
{
    public void Configure(EntityTypeBuilder<ApprovalStep> builder)
    {
        builder.ToTable("approval_workflow_steps");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StepNumber)
            .IsRequired();

        builder.Property(x => x.AssignedApproverUserId)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Comments)
            .HasMaxLength(2000);

        builder.Property<Guid>("ApprovalWorkflowId")
    .HasColumnName("approval_workflow_id")
    .IsRequired();
    
        builder.HasIndex("ApprovalWorkflowId", nameof(ApprovalStep.StepNumber))
            .IsUnique();

        builder.HasIndex("ApprovalWorkflowId", nameof(ApprovalStep.AssignedApproverUserId));
    }
}
