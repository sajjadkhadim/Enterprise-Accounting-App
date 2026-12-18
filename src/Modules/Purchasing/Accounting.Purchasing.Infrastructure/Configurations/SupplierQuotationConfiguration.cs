using Accounting.Purchasing.Domain.Quotations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Purchasing.Infrastructure.Configurations;

public sealed class SupplierQuotationConfiguration
    : IEntityTypeConfiguration<SupplierQuotation>
{
    public void Configure(EntityTypeBuilder<SupplierQuotation> builder)
    {
        builder.ToTable("supplier_quotations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.RequestForQuotationId)
            .IsRequired();

        builder.Property(x => x.RfqSupplierInvitationId)
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .IsRequired();

        builder.Property(x => x.QuotationNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.QuotationDateUtc)
            .IsRequired();

        builder.Property(x => x.ValidUntilUtc)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.PaymentTerms)
            .HasMaxLength(2000);

        builder.Property(x => x.DeliveryTerms)
            .HasMaxLength(2000);

        builder.Property(x => x.Notes)
            .HasMaxLength(4000);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.QuotationNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.RfqSupplierInvitationId
        }).IsUnique();

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey("SupplierQuotationId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}