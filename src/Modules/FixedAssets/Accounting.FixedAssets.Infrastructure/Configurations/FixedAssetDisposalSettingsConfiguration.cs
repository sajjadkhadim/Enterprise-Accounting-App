
using Accounting.FixedAssets.Domain.Disposal.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetDisposalSettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetDisposalSettings>
{
    public void Configure(EntityTypeBuilder<FixedAssetDisposalSettings> builder)
    {
        builder.ToTable("fixed_asset_disposal_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisposalProceedsAccountId)
            .IsRequired();

        builder.Property(x => x.GainOnDisposalAccountId)
            .IsRequired();

        builder.Property(x => x.LossOnDisposalAccountId)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.AccountingBookId
        });
    }
}
