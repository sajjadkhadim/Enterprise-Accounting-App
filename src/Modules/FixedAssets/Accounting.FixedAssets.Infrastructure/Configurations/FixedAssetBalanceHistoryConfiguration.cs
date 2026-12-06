using Accounting.FixedAssets.Domain.Reconciliation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetBalanceHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetBalanceHistory>
{
    public void Configure(EntityTypeBuilder<FixedAssetBalanceHistory> builder)
    {
        builder.ToTable("fixed_asset_balance_history", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_balance_history_acquisition_cost",
                "acquisition_cost >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_balance_history_accumulated_depreciation",
                "accumulated_depreciation >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_balance_history_accumulated_impairment",
                "accumulated_impairment >= 0");

            table.HasCheckConstraint(
                "ck_fixed_asset_balance_history_net_book_value",
                "net_book_value >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MovementType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(x => x.AssetAccountId).IsRequired();
        builder.Property(x => x.AccumulatedDepreciationAccountId).IsRequired();

        builder.Property(x => x.AcquisitionCost).HasPrecision(18, 2);
        builder.Property(x => x.AccumulatedDepreciation).HasPrecision(18, 2);
        builder.Property(x => x.AccumulatedImpairment).HasPrecision(18, 2);
        builder.Property(x => x.RevaluationAdjustment).HasPrecision(18, 2);
        builder.Property(x => x.NetBookValue).HasPrecision(18, 2);

        builder.Property(x => x.EffectiveDate).IsRequired();
        builder.Property(x => x.RecordedAtUtc).IsRequired();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.FixedAssetId,
                x.EffectiveDate,
                x.RecordedAtUtc
            })
            .HasDatabaseName("ix_fixed_asset_balance_history_asset_date");

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.EffectiveDate
            })
            .HasDatabaseName("ix_fixed_asset_balance_history_book_date");

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.JournalEntryId
            })
            .HasDatabaseName("ix_fixed_asset_balance_history_journal");

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.FixedAssetId
            })
            .IsUnique()
            .HasFilter("movement_type = 'OpeningBalance'")
            .HasDatabaseName("ux_fixed_asset_balance_history_opening");
    }
}