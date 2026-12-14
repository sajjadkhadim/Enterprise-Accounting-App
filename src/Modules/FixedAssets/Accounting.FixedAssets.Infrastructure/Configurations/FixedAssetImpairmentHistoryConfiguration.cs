
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetImpairmentHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetImpairmentHistory>
{
    public void Configure(EntityTypeBuilder<FixedAssetImpairmentHistory> builder)
    {
        builder.ToTable("fixed_asset_impairment_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.AccountingBookId).IsRequired();
        builder.Property(x => x.ImpairmentId).IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Action)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PerformedByUserId).IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.PerformedAtUtc).IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.ImpairmentId,
            x.PerformedAtUtc
        });

        builder.HasOne<FixedAssetImpairment>()
            .WithMany()
            .HasForeignKey(x => x.ImpairmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
