
using Accounting.FixedAssets.Domain.Disposal.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetDisposalConfiguration
    : IEntityTypeConfiguration<FixedAssetDisposal>
{
    public void Configure(EntityTypeBuilder<FixedAssetDisposal> builder)
    {
        builder.ToTable("fixed_asset_disposals", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_disposals_original_cost",
                "original_cost > 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_disposals_accumulated_depreciation",
                "accumulated_depreciation >= 0 AND accumulated_depreciation <= original_cost");

            table.HasCheckConstraint(
                "ck_fixed_asset_disposals_accumulated_impairment",
                "accumulated_impairment >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_disposals_net_book_value",
                "net_book_value >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_disposals_proceeds",
                "disposal_proceeds >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisposalMethod)
            .IsRequired();

        builder.Property(x => x.OriginalCost)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.AccumulatedDepreciation)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.AccumulatedImpairment)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.RevaluationAdjustment)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.NetBookValue)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.DisposalProceeds)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.GainOrLoss)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Accounting.FixedAssets.Domain.Assets.Entities.FixedAsset>()
            .WithMany()
            .HasForeignKey(x => x.FixedAssetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.DisposalDate
        });
    }
}
