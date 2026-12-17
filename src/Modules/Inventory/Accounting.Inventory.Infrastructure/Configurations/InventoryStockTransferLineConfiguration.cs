
using Accounting.Inventory.Domain.StockTransfers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryStockTransferLineConfiguration
    : IEntityTypeConfiguration<InventoryStockTransferLine>
{
    public void Configure(EntityTypeBuilder<InventoryStockTransferLine> builder)
    {
        builder.ToTable("inventory_stock_transfer_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.StockTransferId)
            .IsRequired();

        builder.Property(x => x.InventoryItemId)
            .IsRequired();

        builder.Property(x => x.SourceWarehouseId)
            .IsRequired();

        builder.Property(x => x.DestinationWarehouseId)
            .IsRequired();

        builder.Property(x => x.SourceWarehouseLocationId);

        builder.Property(x => x.DestinationWarehouseLocationId);

        builder.Property(x => x.TransferQuantity)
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
            x.StockTransferId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.InventoryItemId,
            x.SourceWarehouseId,
            x.DestinationWarehouseId
        });
    }
}
