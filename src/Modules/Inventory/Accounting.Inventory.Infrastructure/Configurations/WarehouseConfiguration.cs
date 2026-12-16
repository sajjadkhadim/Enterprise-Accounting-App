
using Accounting.Inventory.Domain.Warehouse.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using WarehouseEntity = Accounting.Inventory.Domain.Warehouse.Entities.Warehouse;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class WarehouseConfiguration
    : IEntityTypeConfiguration<WarehouseEntity>
{
    public void Configure(EntityTypeBuilder<WarehouseEntity> builder)
    {
        builder.ToTable("warehouses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.WarehouseCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.WarehouseName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.Property(x => x.ContactPerson)
            .HasMaxLength(150);

        builder.Property(x => x.ContactNumber)
            .HasMaxLength(50);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.WarehouseCode
        })
        .IsUnique();
    }
}
