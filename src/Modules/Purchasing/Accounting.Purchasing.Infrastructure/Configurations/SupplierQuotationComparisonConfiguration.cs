
using Accounting.Purchasing.Domain.Quotations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierQuotationComparisonConfiguration
    : IEntityTypeConfiguration<SupplierQuotationComparison>
{
    public void Configure(EntityTypeBuilder<SupplierQuotationComparison> builder)
    {
        builder.ToTable("supplier_quotation_comparisons");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.RequestForQuotationId)
            .IsRequired();

        builder.Property(x => x.ComparisonNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ComparisonDateUtc)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(x => x.CreatedByUserId)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.ComparisonNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.RequestForQuotationId
        });

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey("SupplierQuotationComparisonId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .HasField("_lines")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
