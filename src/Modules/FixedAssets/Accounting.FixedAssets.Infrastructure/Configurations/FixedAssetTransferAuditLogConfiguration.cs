
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetTransferAuditLogConfiguration
    : IEntityTypeConfiguration<FixedAssetTransferAuditLog>
{
    public void Configure(EntityTypeBuilder<FixedAssetTransferAuditLog> builder)
    {
        builder.ToTable("fixed_asset_transfer_audit_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransferId)
            .IsRequired();

        builder.Property(x => x.Action)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.PerformedByUserId)
            .IsRequired();

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.Property(x => x.PreviousValuationMethod)
            .HasConversion<int?>()
            .HasColumnName("previous_valuation_method");

        builder.Property(x => x.NewValuationMethod)
            .HasConversion<int?>()
            .HasColumnName("new_valuation_method");

        builder.Property(x => x.PreviousTransferValue)
            .HasColumnName("previous_transfer_value")
            .HasPrecision(18, 2);

        builder.Property(x => x.NewTransferValue)
            .HasColumnName("new_transfer_value")
            .HasPrecision(18, 2);

        // Previous carrying-value snapshots.

        builder.Property(x => x.PreviousAcquisitionCost)
            .HasColumnName("previous_acquisition_cost")
            .HasPrecision(18, 2);

        builder.Property(x => x.PreviousAccumulatedDepreciation)
            .HasColumnName("previous_accumulated_depreciation")
            .HasPrecision(18, 2);

        builder.Property(x => x.PreviousAccumulatedImpairment)
            .HasColumnName("previous_accumulated_impairment")
            .HasPrecision(18, 2);

        builder.Property(x => x.PreviousRevaluationAdjustment)
            .HasColumnName("previous_revaluation_adjustment")
            .HasPrecision(18, 2);

        builder.Property(x => x.PreviousNetBookValue)
            .HasColumnName("previous_net_book_value")
            .HasPrecision(18, 2);

        // New carrying-value snapshots.

        builder.Property(x => x.NewAcquisitionCost)
            .HasColumnName("new_acquisition_cost")
            .HasPrecision(18, 2);

        builder.Property(x => x.NewAccumulatedDepreciation)
            .HasColumnName("new_accumulated_depreciation")
            .HasPrecision(18, 2);

        builder.Property(x => x.NewAccumulatedImpairment)
            .HasColumnName("new_accumulated_impairment")
            .HasPrecision(18, 2);

        builder.Property(x => x.NewRevaluationAdjustment)
            .HasColumnName("new_revaluation_adjustment")
            .HasPrecision(18, 2);

        builder.Property(x => x.NewNetBookValue)
            .HasColumnName("new_net_book_value")
            .HasPrecision(18, 2);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.TransferId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.PerformedByUserId
        });
    }
}
