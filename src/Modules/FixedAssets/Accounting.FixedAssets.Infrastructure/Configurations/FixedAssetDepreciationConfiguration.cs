
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetDepreciationConfiguration
    : IEntityTypeConfiguration<FixedAssetDepreciation>
{
    public void Configure(EntityTypeBuilder<FixedAssetDepreciation> builder)
    {
        builder.ToTable("fixed_asset_depreciations", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_depreciations_amount",
                "depreciation_amount >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_depreciations_accumulated",
                "accumulated_depreciation_before >= 0 AND accumulated_depreciation_after >= accumulated_depreciation_before");

            table.HasCheckConstraint(
                "ck_fixed_asset_depreciations_period",
                "period_end_date >= period_start_date");

            table.HasCheckConstraint(
                "ck_fixed_asset_depreciations_units_produced",
                "units_produced IS NULL OR units_produced >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_depreciations_status_amount",
                "((status = 5 AND depreciation_amount = 0 AND journal_entry_id IS NULL) OR (status <> 5 AND depreciation_amount > 0))");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DepreciationAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.AccumulatedDepreciationBefore)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.AccumulatedDepreciationAfter)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.UnitsProduced)
            .HasPrecision(18, 4);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<FixedAsset>()
            .WithMany()
            .HasForeignKey(x => x.FixedAssetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId,
            x.PeriodStartDate,
            x.PeriodEndDate
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status
        });
    }
}
