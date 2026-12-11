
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

            table.HasCheckConstraint(
                "ck_fixed_asset_disposals_disposal_costs",
                "disposal_costs >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_disposals_percentage",
                """
                (disposal_scope = 1 AND disposal_percentage = 100)
                OR
                (disposal_scope = 2 AND disposal_percentage > 0 AND disposal_percentage < 100)
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisposalMethod)
            .IsRequired();

        builder.Property(x => x.DisposalScope)
            .IsRequired();

        builder.Property(x => x.DisposalPercentage)
            .HasPrecision(5, 2)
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

        builder.Property(x => x.DisposalCosts)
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

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.RejectionReason)
                .HasMaxLength(500);

        builder.Property(x => x.PostedAtUtc);

        builder.Property(x => x.SubmittedAtUtc);

        builder.Property(x => x.ApprovedAtUtc);

        builder.Property(x => x.RejectedAtUtc);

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
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.DisposalDate
        });

    }
}
