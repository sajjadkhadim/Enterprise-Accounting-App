using Accounting.Inventory.Domain.PurchaseReturns.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class PurchaseReturnLineConfiguration
    : IEntityTypeConfiguration<PurchaseReturnLine>
{
    public void Configure(EntityTypeBuilder<PurchaseReturnLine> builder)
    {
        builder.ToTable("purchase_return_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.PurchaseReturnId)
            .IsRequired();

        builder.Property(x => x.GoodsReceiptLineId)
            .IsRequired();

        builder.Property(x => x.InventoryItemId)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.WarehouseLocationId);

        builder.Property(x => x.ReturnQuantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.UnitCost)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Ignore(x => x.LineTotal);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PurchaseReturnId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.GoodsReceiptLineId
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