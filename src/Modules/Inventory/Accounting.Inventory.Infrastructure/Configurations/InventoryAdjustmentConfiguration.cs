
using Accounting.Inventory.Domain.Adjustments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class InventoryAdjustmentConfiguration
    : IEntityTypeConfiguration<InventoryAdjustment>
{
    public void Configure(EntityTypeBuilder<InventoryAdjustment> builder)
    {
        builder.ToTable("inventory_adjustments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AdjustmentNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.AdjustmentDateUtc)
            .IsRequired();

        builder.Property(x => x.AdjustmentType)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(500)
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

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.AdjustmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AdjustmentNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.WarehouseId,
            x.AdjustmentDateUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.JournalEntryId
        });
    }
}
