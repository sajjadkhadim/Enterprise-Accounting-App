
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsuranceCoverageConfiguration
    : IEntityTypeConfiguration<FixedAssetInsuranceCoverage>
{
    public void Configure(EntityTypeBuilder<FixedAssetInsuranceCoverage> builder)
    {
        builder.ToTable("fixed_asset_insurance_coverages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InsuredValue)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.InsurancePolicyId,
            x.FixedAssetId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId
        });

        builder.HasOne<FixedAssetInsurancePolicy>()
            .WithMany()
            .HasForeignKey(x => x.InsurancePolicyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
