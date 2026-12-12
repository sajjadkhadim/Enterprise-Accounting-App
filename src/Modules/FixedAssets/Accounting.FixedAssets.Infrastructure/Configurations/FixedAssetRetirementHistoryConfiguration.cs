
using Accounting.FixedAssets.Domain.Retirement.Entities;
using Accounting.FixedAssets.Domain.Retirement.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetRetirementHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetRetirementHistory>
{
    public void Configure(EntityTypeBuilder<FixedAssetRetirementHistory> builder)
    {
        builder.ToTable("fixed_asset_retirement_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.RetirementId)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Action)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PerformedByUserId)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.RetirementId,
            x.PerformedAtUtc
        });

        builder.HasOne<FixedAssetRetirement>()
            .WithMany()
            .HasForeignKey(x => x.RetirementId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
