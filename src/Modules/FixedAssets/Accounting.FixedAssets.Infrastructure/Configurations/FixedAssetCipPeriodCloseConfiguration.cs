
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetCipPeriodCloseConfiguration
    : IEntityTypeConfiguration<FixedAssetCipPeriodClose>
{
    public void Configure(
        EntityTypeBuilder<FixedAssetCipPeriodClose> builder)
    {
        builder.ToTable("fixed_asset_cip_period_closes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.FiscalPeriodId)
            .IsRequired();

        builder.Property(x => x.ClosedAtUtc)
            .IsRequired();

        builder.Property(x => x.ClosedByUserId)
            .IsRequired();

        builder.Property(x => x.TotalProjects)
            .IsRequired();

        builder.Property(x => x.ReconciledProjects)
            .IsRequired();

        builder.Property(x => x.TotalAccumulatedCost)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired()
            .HasDefaultValue("AED");

        builder.Property(x => x.Status)
            .HasMaxLength(30)
            .IsRequired()
            .HasDefaultValue("Closed");

        builder.Property(x => x.ClosingComments)
            .HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FiscalPeriodId
        })
        .IsUnique();
    }
}
