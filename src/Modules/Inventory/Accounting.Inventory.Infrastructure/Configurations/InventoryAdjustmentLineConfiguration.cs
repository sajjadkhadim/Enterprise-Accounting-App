
using Accounting.Inventory.Domain.Adjustments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryAdjustmentLineConfiguration
    : IEntityTypeConfiguration<InventoryAdjustmentLine>
{
    public void Configure(EntityTypeBuilder<InventoryAdjustmentLine> builder)
    {
        builder.ToTable("inventory_adjustment_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AdjustmentId)
            .IsRequired();

        builder.Property(x => x.InventoryItemId)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.WarehouseLocationId);

        builder.Property(x => x.Quantity)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.UnitCost)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.LineTotal)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AdjustmentId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.InventoryItemId,
            x.WarehouseId
        });
    }
}
