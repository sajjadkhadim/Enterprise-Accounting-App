
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public class FixedAssetCipCostConfiguration
    : IEntityTypeConfiguration<FixedAssetCipCost>
{
    public void Configure(EntityTypeBuilder<FixedAssetCipCost> builder)
    {
        builder.ToTable("fixed_asset_cip_costs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CostReference)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.CostCategory)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.CurrencyCode)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.VendorName)
            .HasMaxLength(200);

        builder.Property(x => x.SourceDocumentReference)
            .HasMaxLength(100);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CostReference
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CipProjectId,
            x.TransactionDateUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CapitalizedFixedAssetId
        });
    }
}
