
namespace Accounting.FixedAssets.Infrastructure.Persistence.Configurations;

using Accounting.FixedAssets.Domain.Categories.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class FixedAssetCategoryMeasurementHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetCategoryMeasurementHistory>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetCategoryMeasurementHistory> builder)
    {
        builder.ToTable("fixed_asset_category_measurement_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .HasColumnName("company_id")
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .HasColumnName("accounting_book_id")
            .IsRequired();

        builder.Property(x => x.FixedAssetCategoryId)
            .HasColumnName("fixed_asset_category_id")
            .IsRequired();

        builder.Property(x => x.MeasurementModel)
            .HasColumnName("measurement_model")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.EffectiveFromDate)
            .HasColumnName("effective_from_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.EffectiveToDate)
            .HasColumnName("effective_to_date")
            .HasColumnType("date");

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.FixedAssetCategoryId,
                x.EffectiveFromDate
            })
            .IsUnique();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.FixedAssetCategoryId,
                x.EffectiveToDate
            });
    }
}
