
using Accounting.Inventory.Domain.GoodsReceipts.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class GoodsReceiptLineConfiguration
    : IEntityTypeConfiguration<GoodsReceiptLine>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptLine> builder)
    {
        builder.ToTable("goods_receipt_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.GoodsReceiptId)
            .IsRequired();

        builder.Property(x => x.PurchaseOrderLineId)
            .IsRequired(false);

        builder.Property(x => x.InventoryItemId)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.WarehouseLocationId);

        builder.Property(x => x.ReceivedQuantity)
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
            x.GoodsReceiptId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PurchaseOrderLineId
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
