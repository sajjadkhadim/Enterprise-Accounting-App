using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class AssetRevaluationSettingsConfiguration
    : IEntityTypeConfiguration<AssetRevaluationSettings>
{
    public void Configure(
        EntityTypeBuilder<AssetRevaluationSettings> builder)
    {
        builder.ToTable("fixed_asset_revaluation_settings");

        builder.HasKey(x => x.Id);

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

        builder.Property(x => x.IsActive)
            .IsRequired();
    }
}