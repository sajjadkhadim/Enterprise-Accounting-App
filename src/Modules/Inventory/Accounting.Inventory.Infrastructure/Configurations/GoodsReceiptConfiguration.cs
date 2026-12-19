
using Accounting.Inventory.Domain.GoodsReceipts.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class GoodsReceiptConfiguration
    : IEntityTypeConfiguration<GoodsReceipt>
{
    public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
    {
        builder.ToTable("goods_receipts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.ReceiptNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .IsRequired();

        builder.Property(x => x.SupplierName)
            .HasMaxLength(200);

        builder.Property(x => x.SupplierReference)
            .HasMaxLength(100);

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.ReceiptDateUtc)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.PostedAtUtc);

        builder.Property(x => x.PostedByUserId);

        builder.Property(x => x.JournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.PurchaseOrderId)
            .IsRequired(false);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.GoodsReceiptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.ReceiptNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.WarehouseId,
            x.ReceiptDateUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SupplierId,
            x.ReceiptDateUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.JournalEntryId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PurchaseOrderId
        });
    }
}
