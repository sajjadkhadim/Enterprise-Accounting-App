using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetDepreciationVarianceSettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetDepreciationVarianceSettings>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetDepreciationVarianceSettings> builder)
    {
        builder.ToTable("fixed_asset_depreciation_variance_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.WarningThresholdPercentage)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.CriticalThresholdPercentage)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.WarningThresholdAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CriticalThresholdAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId
        })
        .IsUnique()
        .HasDatabaseName(
            "ux_fixed_asset_depreciation_variance_settings_scope");
    }
}