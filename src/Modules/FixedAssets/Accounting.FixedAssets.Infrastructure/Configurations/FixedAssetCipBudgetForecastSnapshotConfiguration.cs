
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public class FixedAssetCipBudgetForecastSnapshotConfiguration
    : IEntityTypeConfiguration<FixedAssetCipBudgetForecastSnapshot>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetCipBudgetForecastSnapshot> builder)
    {
        builder.ToTable("fixed_asset_cip_budget_forecast_snapshots");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ApprovedBudget)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ActualCostAtForecast)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ForecastedTotalCost)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(x => x.ForecastedAtUtc)
            .IsRequired();

        builder.Property(x => x.ExpectedCompletionDateUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CipProjectId,
            x.ForecastedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CipProjectId
        });
    }
}
