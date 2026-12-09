
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsuranceAuditLogConfiguration
    : IEntityTypeConfiguration<FixedAssetInsuranceAuditLog>
{
    public void Configure(EntityTypeBuilder<FixedAssetInsuranceAuditLog> builder)
    {
        builder.ToTable("fixed_asset_insurance_audit_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Action)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.PreviousValue)
            .HasMaxLength(4000);

        builder.Property(x => x.NewValue)
            .HasMaxLength(4000);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.PerformedByUserId)
            .IsRequired();

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.InsurancePolicyId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.InsuranceClaimId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.PerformedAtUtc
        });
    }
}
