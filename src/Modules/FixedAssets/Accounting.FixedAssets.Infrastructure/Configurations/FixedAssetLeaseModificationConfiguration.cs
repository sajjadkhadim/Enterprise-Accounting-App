
using Accounting.FixedAssets.Domain.Leases.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetLeaseModificationConfiguration
    : IEntityTypeConfiguration<FixedAssetLeaseModification>
{
    public void Configure(EntityTypeBuilder<FixedAssetLeaseModification> builder)
    {
        builder.ToTable("fixed_asset_lease_modifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ModificationType).HasConversion<int>();

        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.LiabilityBefore).HasPrecision(19, 4);
        builder.Property(x => x.LiabilityAfter).HasPrecision(19, 4);
        builder.Property(x => x.RightOfUseAssetAdjustment).HasPrecision(19, 4);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.LeaseId,
            x.ModificationDate
        });

        builder.HasIndex(x => x.JournalEntryId);
    }
}
