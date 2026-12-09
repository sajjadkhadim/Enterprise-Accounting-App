using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsuranceRenewalHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetInsuranceRenewalHistory>
{
    public void Configure(EntityTypeBuilder<FixedAssetInsuranceRenewalHistory> builder)
    {
        builder.ToTable("fixed_asset_insurance_renewal_histories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OriginalPolicyNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.RenewedPolicyNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.PreviousCoverageAmount).HasPrecision(18, 2);
        builder.Property(x => x.NewCoverageAmount).HasPrecision(18, 2);
        builder.Property(x => x.PreviousPremiumAmount).HasPrecision(18, 2);
        builder.Property(x => x.NewPremiumAmount).HasPrecision(18, 2);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.OriginalPolicyId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.RenewedPolicyId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.RenewedAtUtc
        });
    }
}