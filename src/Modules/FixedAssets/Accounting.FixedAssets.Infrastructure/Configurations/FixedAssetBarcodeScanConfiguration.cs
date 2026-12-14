
using Accounting.FixedAssets.Domain.Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetBarcodeScanConfiguration
    : IEntityTypeConfiguration<FixedAssetBarcodeScan>
{
    public void Configure(EntityTypeBuilder<FixedAssetBarcodeScan> builder)
    {
        builder.ToTable("fixed_asset_barcode_scans");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DeviceIdentifier)
            .HasMaxLength(200);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.ScannedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.FixedAssetId,
            x.ScannedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.BarcodeId,
            x.ScannedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.ScannedByUserId,
            x.ScannedAtUtc
        });
    }
}
