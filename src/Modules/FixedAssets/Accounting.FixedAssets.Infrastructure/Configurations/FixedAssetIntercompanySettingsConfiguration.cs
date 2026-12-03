
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetIntercompanySettingsConfiguration
    : IEntityTypeConfiguration<FixedAssetIntercompanySettings>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetIntercompanySettings> builder)
    {
        builder.ToTable("fixed_asset_intercompany_settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.DueFromAccountId)
            .IsRequired();

        builder.Property(x => x.DueToAccountId)
            .IsRequired();

        builder.Property(x => x.IsActive)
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
        .IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.DueFromAccountId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.DueToAccountId
        });
    }
}
