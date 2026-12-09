
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsuranceSettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetInsuranceSettings>
{
    public void Configure(EntityTypeBuilder<FixedAssetInsuranceSettings> builder)
    {
        builder.ToTable("fixed_asset_insurance_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.InsuranceRecoveryAccountId);

        builder.Property(x => x.InsuranceReceivableAccountId);

        builder.Property(x => x.InsurancePremiumExpenseAccountId);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .IsUnique()
            .HasDatabaseName("ux_fixed_asset_insurance_settings_scope");
    }
}
