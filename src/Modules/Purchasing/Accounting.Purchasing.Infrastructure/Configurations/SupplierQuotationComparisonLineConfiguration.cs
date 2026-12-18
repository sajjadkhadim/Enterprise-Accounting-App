
using Accounting.Purchasing.Domain.Quotations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierQuotationComparisonLineConfiguration
    : IEntityTypeConfiguration<SupplierQuotationComparisonLine>
{
    public void Configure(EntityTypeBuilder<SupplierQuotationComparisonLine> builder)
    {
        builder.ToTable("supplier_quotation_comparison_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SupplierQuotationId)
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .IsRequired();

        builder.Property(x => x.SupplierName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.QuotationNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Subtotal)
            .HasPrecision(18, 2);

        builder.Property(x => x.TotalDiscount)
            .HasPrecision(18, 2);

        builder.Property(x => x.TotalTax)
            .HasPrecision(18, 2);

        builder.Property(x => x.GrandTotal)
            .HasPrecision(18, 2);

        builder.Property(x => x.PaymentTerms)
            .HasMaxLength(500);

        builder.Property(x => x.DeliveryTerms)
            .HasMaxLength(1000);

        builder.Property(x => x.EvaluationNotes)
            .HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.SupplierQuotationId
        });

        builder.HasIndex(x => new
        {
            x.SupplierId
        });

        builder.HasIndex("SupplierQuotationComparisonId", nameof(SupplierQuotationComparisonLine.SupplierQuotationId))
            .IsUnique();
    }
}
