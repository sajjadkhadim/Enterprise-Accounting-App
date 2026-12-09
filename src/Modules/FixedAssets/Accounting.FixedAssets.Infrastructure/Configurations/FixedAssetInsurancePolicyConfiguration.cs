
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsurancePolicyConfiguration
    : IEntityTypeConfiguration<FixedAssetInsurancePolicy>
{
    public void Configure(EntityTypeBuilder<FixedAssetInsurancePolicy> builder)
    {
        builder.ToTable("fixed_asset_insurance_policies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PolicyNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.InsurerName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.InsurerContact)
            .HasMaxLength(200);

        builder.Property(x => x.CoverageType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CoverageAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.PremiumAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.PolicyNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status,
            x.PolicyEndDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.PolicyStartDate,
            x.PolicyEndDate
        });
    }
}
