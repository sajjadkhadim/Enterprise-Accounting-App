using Accounting.Inventory.Domain.PurchaseReturns.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Inventory.Infrastructure.Configurations;

public sealed class PurchaseReturnConfiguration
    : IEntityTypeConfiguration<PurchaseReturn>
{
    public void Configure(EntityTypeBuilder<PurchaseReturn> builder)
    {
        builder.ToTable("purchase_returns");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.GoodsReceiptId)
            .IsRequired();

        builder.Property(x => x.ReturnNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ReturnDateUtc)
            .IsRequired();

        builder.Property(x => x.WarehouseId)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.SupplierCreditNoteId);

        builder.Property(x => x.JournalEntryId);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.PurchaseReturnId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.ReturnNumber
        }).IsUnique();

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
            x.WarehouseId,
            x.ReturnDateUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.JournalEntryId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.SupplierCreditNoteId
        });
    }
}