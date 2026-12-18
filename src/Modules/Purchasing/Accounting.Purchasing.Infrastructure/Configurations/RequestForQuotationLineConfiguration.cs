
using Accounting.Purchasing.Domain.Rfqs.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class RequestForQuotationLineConfiguration
    : IEntityTypeConfiguration<RequestForQuotationLine>
{
    public void Configure(EntityTypeBuilder<RequestForQuotationLine> builder)
    {
        builder.ToTable("request_for_quotation_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LineNumber)
            .IsRequired();

        builder.Property(x => x.ItemDescription)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.ItemCode)
            .HasMaxLength(100);

        builder.Property(x => x.RequestedQuantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(x => x.UnitOfMeasure)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.RequiredDateUtc);

        builder.Property(x => x.Specifications)
            .HasMaxLength(4000);

        builder.Property<Guid>("RequestForQuotationId")
            .HasColumnName("request_for_quotation_id")
            .IsRequired();

        builder.HasIndex("RequestForQuotationId", nameof(RequestForQuotationLine.LineNumber))
            .IsUnique();
    }
}
