
using Accounting.Inventory.Domain.StockTransfers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryStockTransferConfiguration
    : IEntityTypeConfiguration<InventoryStockTransfer>
{
    public void Configure(EntityTypeBuilder<InventoryStockTransfer> builder)
    {
        builder.ToTable("inventory_stock_transfers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.TransferNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.SourceWarehouseId)
            .IsRequired();

        builder.Property(x => x.DestinationWarehouseId)
            .IsRequired();

        builder.Property(x => x.TransferDateUtc)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.PostedAtUtc);

        builder.Property(x => x.PostedByUserId);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.StockTransferId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.TransferNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SourceWarehouseId,
            x.TransferDateUtc
        });
    }
}
