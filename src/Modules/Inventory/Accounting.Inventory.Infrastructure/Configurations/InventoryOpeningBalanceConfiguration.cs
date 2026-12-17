
using Accounting.Inventory.Domain.OpeningBalances.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryOpeningBalanceConfiguration
    : IEntityTypeConfiguration<InventoryOpeningBalance>
{
    public void Configure(EntityTypeBuilder<InventoryOpeningBalance> builder)
    {
        builder.ToTable("inventory_opening_balances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.InventoryItemId)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.WarehouseLocationId);

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.OpeningDateUtc)
            .IsRequired();

        builder.Property(x => x.OpeningQuantity)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.UnitCost)
            .HasPrecision(20, 6)
            .IsRequired();

        builder.Property(x => x.TotalValue)
            .HasPrecision(20, 6)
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

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.ReferenceNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.InventoryItemId,
            x.WarehouseId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.JournalEntryId
        });
    }
}
