
using Accounting.Inventory.Domain.Warehouse.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class WarehouseLocationConfiguration
    : IEntityTypeConfiguration<WarehouseLocation>
{
    public void Configure(EntityTypeBuilder<WarehouseLocation> builder)
    {
        builder.ToTable("warehouse_locations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.LocationCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.LocationName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Aisle)
            .HasMaxLength(50);

        builder.Property(x => x.Rack)
            .HasMaxLength(50);

        builder.Property(x => x.Shelf)
            .HasMaxLength(50);

        builder.Property(x => x.Bin)
            .HasMaxLength(50);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.WarehouseId,
            x.LocationCode
        }).IsUnique();
    }
}
