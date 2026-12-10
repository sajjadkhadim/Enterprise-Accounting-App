using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetMaintenanceVendorConfiguration
    : IEntityTypeConfiguration<FixedAssetMaintenanceVendor>
{
    public void Configure(EntityTypeBuilder<FixedAssetMaintenanceVendor> builder)
    {
        builder.ToTable("fixed_asset_maintenance_vendors");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.VendorName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.ContactPerson).HasMaxLength(200);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Phone).HasMaxLength(50);
        builder.Property(x => x.Address).HasMaxLength(1000);
        builder.Property(x => x.TaxRegistrationNumber).HasMaxLength(100);
        builder.Property(x => x.Notes).HasMaxLength(2000);

        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAtUtc).IsRequired();
        builder.Property(x => x.UpdatedAtUtc).IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.VendorName
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.IsActive
        });
    }
}