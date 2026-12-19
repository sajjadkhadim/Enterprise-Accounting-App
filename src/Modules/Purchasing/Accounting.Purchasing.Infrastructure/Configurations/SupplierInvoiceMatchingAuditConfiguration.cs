
using Accounting.Purchasing.Domain.Invoices.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierInvoiceMatchingAuditConfiguration
    : IEntityTypeConfiguration<SupplierInvoiceMatchingAudit>
{
    public void Configure(EntityTypeBuilder<SupplierInvoiceMatchingAudit> builder)
    {
        builder.ToTable("supplier_invoice_matching_audits");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InvoiceNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PurchaseOrderNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.InvoiceGrandTotal)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.PurchaseOrderTotal)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.TotalAmountVariance)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.IsFullyMatched).IsRequired();
        builder.Property(x => x.MatchedLineCount).IsRequired();
        builder.Property(x => x.UnmatchedLineCount).IsRequired();
        builder.Property(x => x.MatchedByUserId).IsRequired();
        builder.Property(x => x.MatchedAtUtc).IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SupplierInvoiceId
        });

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey("MatchingAuditId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .HasField("_lines")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
