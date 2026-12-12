
using Accounting.FixedAssets.Domain.Retirement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetRetirementConfiguration
    : IEntityTypeConfiguration<FixedAssetRetirement>
{
    public void Configure(EntityTypeBuilder<FixedAssetRetirement> builder)
    {
        builder.ToTable("fixed_asset_retirements", table =>
        {
            table.HasCheckConstraint(
                "ck_fixed_asset_retirements_decommissioning_cost",
                "decommissioning_cost >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.FixedAssetId)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.RetirementDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.DecommissioningCost)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.EvidenceReference)
            .HasMaxLength(500);

        builder.Property(x => x.EvidenceFileName)
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.Status
        });

        builder.HasOne<Accounting.FixedAssets.Domain.Assets.Entities.FixedAsset>()
            .WithMany()
            .HasForeignKey(x => x.FixedAssetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
