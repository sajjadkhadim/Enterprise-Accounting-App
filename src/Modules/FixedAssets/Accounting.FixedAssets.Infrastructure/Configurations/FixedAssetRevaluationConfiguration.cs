using Accounting.FixedAssets.Domain.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetRevaluationConfiguration
    : IEntityTypeConfiguration<FixedAsset>
{
    public void Configure(EntityTypeBuilder<FixedAsset> builder)
    {
        builder.Property(x => x.RevaluationAdjustment)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(x => x.AccumulatedImpairment)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(x => x.RevaluationSurplusBalance)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
    }
}