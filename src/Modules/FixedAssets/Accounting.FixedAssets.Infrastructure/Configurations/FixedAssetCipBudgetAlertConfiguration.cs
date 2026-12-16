using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public class FixedAssetCipBudgetAlertConfiguration
    : IEntityTypeConfiguration<FixedAssetCipBudgetAlert>
{
    public void Configure(EntityTypeBuilder<FixedAssetCipBudgetAlert> builder)
    {
        builder.ToTable("fixed_asset_cip_budget_alerts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AlertType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.ApprovedBudget)
            .HasPrecision(18, 2);

        builder.Property(x => x.AccumulatedCost)
            .HasPrecision(18, 2);

        builder.Property(x => x.UtilizationPercentage)
            .HasPrecision(18, 2);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.Severity)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("Warning");

        builder.Property(x => x.EscalationLevel)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.LastEscalatedAtUtc);

        builder.Property(x => x.IsResolved)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.ResolvedByUserId);

        builder.Property(x => x.ResolvedAtUtc);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CipProjectId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AlertType,
            x.CreatedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CipProjectId,
            x.AlertType,
            x.IsAcknowledged
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.IsAcknowledged,
            x.IsResolved,
            x.Severity
        });
    }
}