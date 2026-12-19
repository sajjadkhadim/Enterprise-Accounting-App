
using Accounting.Purchasing.Domain.Invoices.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierInvoiceMatchingAuditLineConfiguration
    : IEntityTypeConfiguration<SupplierInvoiceMatchingAuditLine>
{
    public void Configure(EntityTypeBuilder<SupplierInvoiceMatchingAuditLine> builder)
    {
        builder.ToTable("supplier_invoice_matching_audit_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderedQuantity)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.ReceivedQuantity)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.PreviouslyInvoicedQuantity)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.CurrentInvoicedQuantity)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.RemainingReceivableQuantity)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.PurchaseOrderUnitPrice)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.InvoiceUnitPrice)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.QuantityVariance)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.UnitPriceVariance)
            .HasPrecision(18, 4).IsRequired();

        builder.Property(x => x.IsMatched).IsRequired();

        builder.Property(x => x.Discrepancy)
            .HasMaxLength(1000);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.MatchingAuditId,
            x.SupplierInvoiceLineId
        }).IsUnique();
    }
}
