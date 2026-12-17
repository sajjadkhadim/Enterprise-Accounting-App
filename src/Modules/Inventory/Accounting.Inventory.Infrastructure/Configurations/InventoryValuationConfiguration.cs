
using Accounting.Inventory.Domain.Valuation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryValuationConfiguration
    : IEntityTypeConfiguration<InventoryValuation>
{
    public void Configure(EntityTypeBuilder<InventoryValuation> builder)
    {
        builder.ToTable("inventory_valuations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.InventoryItemId)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.WarehouseLocationId);

        builder.Property(x => x.CostingMethod)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.QuantityOnHand)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.UnitCost)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.TotalValue)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.ValuationDateUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.InventoryItemId,
            x.WarehouseId,
            x.WarehouseLocationId,
            x.CostingMethod,
            x.CurrencyCode
        }).IsUnique();
    }
}
