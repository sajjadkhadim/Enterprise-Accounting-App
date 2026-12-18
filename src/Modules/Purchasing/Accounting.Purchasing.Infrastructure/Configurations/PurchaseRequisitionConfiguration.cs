
using Accounting.Purchasing.Domain.Requisitions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class PurchaseRequisitionConfiguration
    : IEntityTypeConfiguration<PurchaseRequisition>
{
    public void Configure(EntityTypeBuilder<PurchaseRequisition> builder)
    {
        builder.ToTable("purchase_requisitions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.RequisitionNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.RequisitionDateUtc)
            .IsRequired();

        builder.Property(x => x.RequestedByUserId)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.ApprovalWorkflowId)
            .IsRequired(false);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.RequisitionNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.ApprovalWorkflowId
        });

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey("PurchaseRequisitionId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
