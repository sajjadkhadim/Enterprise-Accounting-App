
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public sealed class CustomerInvoiceConfiguration
    : IEntityTypeConfiguration<CustomerInvoice>
{
    public void Configure(EntityTypeBuilder<CustomerInvoice> builder)
    {
        builder.ToTable("customer_invoices", table =>
        {
            table.HasCheckConstraint(
                "ck_customer_invoices_due_date",
                "due_date >= invoice_date");

            table.HasCheckConstraint(
                "ck_customer_invoices_currency_code",
                "length(currency_code) = 3");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InvoiceNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CustomerReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.InvoiceDate)
            .IsRequired();

        builder.Property(x => x.DueDate)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Ignore(x => x.Subtotal);
        builder.Ignore(x => x.TaxTotal);
        builder.Ignore(x => x.TotalAmount);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.CustomerInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.InvoiceNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CustomerId,
            x.InvoiceDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.Status,
            x.DueDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.JournalEntryId
        })
        .IsUnique()
        .HasFilter("journal_entry_id IS NOT NULL");
    }
}
