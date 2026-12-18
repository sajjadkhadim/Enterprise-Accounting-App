using Accounting.Purchasing.Domain.Quotations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierQuotationLineConfiguration
    : IEntityTypeConfiguration<SupplierQuotationLine>
{
    public void Configure(EntityTypeBuilder<SupplierQuotationLine> builder)
    {
        builder.ToTable("supplier_quotation_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LineNumber)
            .IsRequired();

        builder.Property(x => x.ItemDescription)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.ItemCode)
            .HasMaxLength(100);

        builder.Property(x => x.QuotedQuantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.UnitOfMeasure)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.UnitPrice)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.DiscountPercentage)
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(x => x.TaxPercentage)
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(x => x.ExpectedDeliveryDateUtc);

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.Property<Guid>("SupplierQuotationId")
            .IsRequired();

        builder.HasIndex("SupplierQuotationId", nameof(SupplierQuotationLine.LineNumber))
            .IsUnique();
    }
}