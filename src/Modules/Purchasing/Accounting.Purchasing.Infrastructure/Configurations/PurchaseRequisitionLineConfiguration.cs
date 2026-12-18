
using Accounting.Purchasing.Domain.Requisitions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class PurchaseRequisitionLineConfiguration
    : IEntityTypeConfiguration<PurchaseRequisitionLine>
{
    public void Configure(EntityTypeBuilder<PurchaseRequisitionLine> builder)
    {
        builder.ToTable("purchase_requisition_lines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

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
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.EstimatedUnitPrice)
            .HasPrecision(18, 4);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasIndex("PurchaseRequisitionId", nameof(PurchaseRequisitionLine.LineNumber))
            .IsUnique();
    }
}
