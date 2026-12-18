using Accounting.Purchasing.Domain.PurchaseOrders.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class PurchaseOrderLineConfiguration
    : IEntityTypeConfiguration<PurchaseOrderLine>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderLine> builder)
    {
        builder.ToTable("purchase_order_lines");

        builder.HasKey(x => x.Id);

        builder.Property<Guid>("PurchaseOrderId")
            .IsRequired();

        builder.Property(x => x.LineNumber)
            .IsRequired();

        builder.Property(x => x.ItemDescription)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.ItemCode)
            .HasMaxLength(100);

        builder.Property(x => x.OrderedQuantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.ReceivedQuantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.UnitOfMeasure)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.UnitPrice)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.DiscountPercentage)
            .HasPrecision(9, 4)
            .IsRequired();

        builder.Property(x => x.TaxPercentage)
            .HasPrecision(9, 4)
            .IsRequired();

        builder.Property(x => x.ExpectedDeliveryDateUtc);

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.Property(x => x.InventoryItemId)
            .HasColumnName("inventory_item_id");

        builder.HasIndex("PurchaseOrderId", nameof(PurchaseOrderLine.LineNumber))
            .IsUnique();
    }
}