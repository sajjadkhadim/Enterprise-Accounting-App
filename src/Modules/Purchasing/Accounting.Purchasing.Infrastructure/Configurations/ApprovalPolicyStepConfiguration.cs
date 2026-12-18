
using Accounting.Purchasing.Domain.Approvals.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Approvals.Configurations;

public sealed class ApprovalPolicyStepConfiguration
    : IEntityTypeConfiguration<ApprovalPolicyStep>
{
    public void Configure(EntityTypeBuilder<ApprovalPolicyStep> builder)
    {
        builder.ToTable("approval_policy_steps");

        builder.HasKey(x => x.Id);

        builder.Property<Guid>("ApprovalPolicyId")
            .HasColumnName("approval_policy_id")
            .IsRequired();

        builder.Property(x => x.StepNumber)
            .IsRequired();

        builder.Property(x => x.AssignedApproverUserId)
            .IsRequired();

        builder.HasIndex("ApprovalPolicyId", nameof(ApprovalPolicyStep.StepNumber))
            .IsUnique();

        builder.HasIndex("ApprovalPolicyId", nameof(ApprovalPolicyStep.AssignedApproverUserId));
    }
}
