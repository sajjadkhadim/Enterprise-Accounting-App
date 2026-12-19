
using Accounting.Purchasing.Domain.Invoices.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierInvoiceLineConfiguration
    : IEntityTypeConfiguration<SupplierInvoiceLine>
{
    public void Configure(EntityTypeBuilder<SupplierInvoiceLine> builder)
    {
        builder.ToTable("supplier_invoice_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AccountId);

        builder.Property(x => x.ItemDescription)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.ItemCode)
            .HasMaxLength(100);

        builder.Property(x => x.UnitOfMeasure)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.InvoicedQuantity)
            .HasPrecision(18, 4)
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

        builder.HasIndex("SupplierInvoiceId", nameof(SupplierInvoiceLine.LineNumber))
            .IsUnique();

        builder.HasIndex(x => x.PurchaseOrderLineId);

        builder.HasIndex(x => x.InventoryItemId);


    }
}
