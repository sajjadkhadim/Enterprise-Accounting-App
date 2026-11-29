
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public sealed class CustomerInvoiceLineConfiguration
    : IEntityTypeConfiguration<CustomerInvoiceLine>
{
    public void Configure(EntityTypeBuilder<CustomerInvoiceLine> builder)
    {
        builder.ToTable("customer_invoice_lines", table =>
        {
            table.HasCheckConstraint(
                "ck_customer_invoice_lines_quantity",
                "quantity > 0");

            table.HasCheckConstraint(
                "ck_customer_invoice_lines_unit_price",
                "unit_price > 0");

            table.HasCheckConstraint(
                "ck_customer_invoice_lines_tax_rate",
                "tax_rate >= 0 AND tax_rate <= 100");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.Property(x => x.UnitPrice)
            .HasPrecision(19, 4)
            .IsRequired();

        builder.Property(x => x.TaxRate)
            .HasPrecision(9, 4)
            .IsRequired();

        builder.Ignore(x => x.Subtotal);
        builder.Ignore(x => x.TaxAmount);
        builder.Ignore(x => x.Total);

        builder.HasIndex(x => x.CustomerInvoiceId);

        builder.HasIndex(x => x.AccountId);
    }
}
