using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class AssetRevaluationConfiguration
    : IEntityTypeConfiguration<AssetRevaluation>
{
    public void Configure(EntityTypeBuilder<AssetRevaluation> builder)
    {
        builder.ToTable("fixed_asset_revaluations", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_revaluations_previous_value",
                "\"previous_carrying_value\" >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_revaluations_new_value",
                "\"new_carrying_value\" >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_revaluations_adjustment",
                "\"adjustment_amount\" = \"new_carrying_value\" - \"previous_carrying_value\"");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.RevaluationType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.PreviousCarryingValue)
            .HasPrecision(18, 2);

        builder.Property(x => x.NewCarryingValue)
            .HasPrecision(18, 2);

        builder.Property(x => x.AdjustmentAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.ValuationMethod)
            .HasMaxLength(100);

        builder.Property(x => x.ValuationReference)
            .HasMaxLength(200);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.ReferenceNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId,
            x.RevaluationDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.Status
        });
    }
}