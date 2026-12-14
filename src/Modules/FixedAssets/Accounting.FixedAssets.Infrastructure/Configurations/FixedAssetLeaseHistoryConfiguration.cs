
using Accounting.FixedAssets.Domain.Leases.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetLeaseHistoryConfiguration
    : IEntityTypeConfiguration<FixedAssetLeaseHistory>
{
    public void Configure(EntityTypeBuilder<FixedAssetLeaseHistory> builder)
    {
        builder.ToTable("fixed_asset_lease_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Action)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.Status).HasConversion<int>();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.LeaseId,
            x.OccurredAt
        });
    }
}
