using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetCipPeriodReopeningRequestConfiguration
    : IEntityTypeConfiguration<FixedAssetCipPeriodReopeningRequest>
{
    public void Configure(EntityTypeBuilder<FixedAssetCipPeriodReopeningRequest> builder)
    {
        builder.ToTable("fixed_asset_cip_period_reopening_requests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("Pending");

        builder.Property(x => x.ReviewComments)
            .HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PeriodCloseId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.RequestedAtUtc
        });
    }
}