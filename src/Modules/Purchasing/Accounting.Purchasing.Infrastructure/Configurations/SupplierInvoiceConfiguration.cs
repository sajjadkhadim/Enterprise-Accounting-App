
using Accounting.Purchasing.Domain.Invoices.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierInvoiceConfiguration
    : IEntityTypeConfiguration<SupplierInvoice>
{
    public void Configure(EntityTypeBuilder<SupplierInvoice> builder)
    {
        builder.ToTable("supplier_invoices");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AccountingBookId);

        builder.Property(x => x.SupplierBillId);

        builder.Property(x => x.JournalEntryId);

        builder.Property(x => x.InvoiceNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.SupplierReference)
            .HasMaxLength(150);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Ignore(x => x.Subtotal);
        builder.Ignore(x => x.TotalDiscount);
        builder.Ignore(x => x.TotalTax);
        builder.Ignore(x => x.GrandTotal);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SupplierId,
            x.InvoiceNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PurchaseOrderId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.ApprovalWorkflowId
        })
        .IsUnique()
        .HasDatabaseName("ux_supplier_invoices_approval_workflow");

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey("SupplierInvoiceId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .HasField("_lines")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
