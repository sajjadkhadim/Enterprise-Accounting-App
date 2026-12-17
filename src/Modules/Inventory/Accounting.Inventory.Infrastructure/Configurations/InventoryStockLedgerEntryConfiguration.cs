
using Accounting.Inventory.Domain.StockLedger.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public class InventoryStockLedgerEntryConfiguration
    : IEntityTypeConfiguration<InventoryStockLedgerEntry>
{
    public void Configure(EntityTypeBuilder<InventoryStockLedgerEntry> builder)
    {
        builder.ToTable("inventory_stock_ledger");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.InventoryItemId)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.WarehouseLocationId);

        builder.Property(x => x.TransactionType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.SourceType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.SourceId)
            .IsRequired();

        builder.Property(x => x.SourceReference)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.TransactionDateUtc)
            .IsRequired();

        builder.Property(x => x.QuantityChange)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.UnitCost)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.ValueChange)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.InventoryItemId,
            x.WarehouseId,
            x.TransactionDateUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SourceType,
            x.SourceId
        });
    }
}
