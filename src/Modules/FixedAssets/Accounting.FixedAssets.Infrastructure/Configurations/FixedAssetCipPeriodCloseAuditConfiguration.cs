using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetCipPeriodCloseAuditConfiguration
    : IEntityTypeConfiguration<FixedAssetCipPeriodCloseAudit>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetCipPeriodCloseAudit> builder)
    {
        builder.ToTable("fixed_asset_cip_period_close_audits");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Action)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Comments)
            .HasMaxLength(2000);

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PeriodCloseId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PerformedByUserId
        });
    }
}