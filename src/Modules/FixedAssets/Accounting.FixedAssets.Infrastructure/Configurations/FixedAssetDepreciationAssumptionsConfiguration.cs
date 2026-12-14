using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Depreciation.Configurations;

public sealed class FixedAssetDepreciationAssumptionsConfiguration
    : IEntityTypeConfiguration<FixedAssetDepreciationAssumptions>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetDepreciationAssumptions> builder)
    {
        builder.ToTable("fixed_asset_depreciation_assumptions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AcquisitionCost)
            .HasPrecision(18, 2);

        builder.Property(x => x.ResidualValue)
            .HasPrecision(18, 2);

        builder.Property(x => x.EstimatedTotalUnits)
            .HasPrecision(18, 4);

        builder.Property(x => x.DepreciationMethod)
            .HasConversion<int>();

        builder.Property(x => x.DepreciationFrequency)
            .HasConversion<int>();

        builder.Property(x => x.ProductionUnitOfMeasure)
            .HasMaxLength(50);

        builder.Property(x => x.ChangeReason)
            .HasColumnName("change_reason")
            .HasConversion<int>()
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId,
            x.EffectiveFromDate
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId,
            x.EffectiveToDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId
        })
        .IsUnique()
        .HasFilter("\"effective_to_date\" IS NULL");

        builder.ToTable(t => t.HasCheckConstraint(
            "ck_fixed_asset_depreciation_assumptions_dates",
            "\"effective_to_date\" IS NULL OR \"effective_to_date\" >= \"effective_from_date\""));
    }
}