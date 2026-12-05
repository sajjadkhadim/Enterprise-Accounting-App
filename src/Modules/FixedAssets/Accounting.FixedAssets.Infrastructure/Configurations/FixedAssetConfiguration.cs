
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Categories.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetConfiguration
    : IEntityTypeConfiguration<FixedAsset>
{
    public void Configure(EntityTypeBuilder<FixedAsset> builder)
    {
        builder.ToTable("fixed_assets", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_assets_acquisition_cost",
                "acquisition_cost > 0");

            table.HasCheckConstraint(
                "ck_fixed_assets_residual_value",
                "residual_value >= 0 AND residual_value <= acquisition_cost");

            table.HasCheckConstraint(
                "ck_fixed_assets_accumulated_depreciation",
                "accumulated_depreciation >= 0 AND accumulated_depreciation <= acquisition_cost - residual_value");

            table.HasCheckConstraint(
                "ck_fixed_assets_useful_life",
                "useful_life_months > 0");

            table.HasCheckConstraint(
                "ck_fixed_assets_estimated_total_units",
                "estimated_total_units IS NULL OR estimated_total_units > 0");

            table.HasCheckConstraint(
                "ck_fixed_assets_production_unit_of_measure",
                "(estimated_total_units IS NULL AND production_unit_of_measure IS NULL) OR " +
                "(estimated_total_units IS NOT NULL AND production_unit_of_measure IS NOT NULL)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AssetCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.SerialNumber)
            .HasMaxLength(100);

        builder.Property(x => x.AcquisitionCost)
            .HasPrecision(18, 2);

        builder.Property(x => x.ResidualValue)
            .HasPrecision(18, 2);

        builder.Property(x => x.AccumulatedDepreciation)
            .HasPrecision(18, 2);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.EstimatedTotalUnits)
            .HasPrecision(18, 4);

        builder.Property(x => x.ProductionUnitOfMeasure)
            .HasMaxLength(30);

        builder.Property(x => x.AcquisitionType)
            .IsRequired();

        builder.Property(x => x.DepreciationMethod)
            .IsRequired();

        builder.Property(x => x.DepreciationFrequency)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.AcquisitionJournalEntryId)
            .HasColumnName("acquisition_journal_entry_id");

        builder.HasOne<FixedAssetCategory>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.AssetCode
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.CategoryId
        });

        builder.HasIndex(x => new 
        { 
            x.TenantId, 
            x.AcquisitionJournalEntryId 
        }).IsUnique()
            .HasFilter("acquisition_journal_entry_id IS NOT NULL");
    }
}
