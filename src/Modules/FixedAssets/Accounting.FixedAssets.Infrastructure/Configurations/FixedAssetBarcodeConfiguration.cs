
using Accounting.FixedAssets.Domain.Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetBarcodeConfiguration
    : IEntityTypeConfiguration<FixedAssetBarcode>
{
    public void Configure(EntityTypeBuilder<FixedAssetBarcode> builder)
    {
        builder.ToTable("fixed_asset_barcodes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BarcodeValue)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.BarcodeType)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.BarcodeValue
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.FixedAssetId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.IsActive
        });
    }
}
