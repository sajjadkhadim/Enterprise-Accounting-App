
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public class FixedAssetCipProjectConfiguration
    : IEntityTypeConfiguration<FixedAssetCipProject>
{
    public void Configure(EntityTypeBuilder<FixedAssetCipProject> builder)
    {
        builder.ToTable("fixed_asset_cip_projects");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProjectCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.ProjectName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.TotalAccumulatedCost)
            .HasPrecision(18, 2);

        builder.Property(x => x.ApprovedBudget)
            .HasPrecision(18, 2);

        builder.Property(x => x.BudgetApprovedAtUtc);

        builder.Property(x => x.BudgetApprovedByUserId);

        builder.Property(x => x.CurrencyCode)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("AED");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.ProjectCode
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.StartDateUtc
        });
    }
}
