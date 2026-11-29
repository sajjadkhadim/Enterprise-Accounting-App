using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public class CustomerCreditNoteApplicationConfiguration
    : IEntityTypeConfiguration<CustomerCreditNoteApplication>
{
    public void Configure(
        EntityTypeBuilder<CustomerCreditNoteApplication> builder)
    {
        builder.ToTable("customer_credit_note_applications", table =>
        {
            table.HasCheckConstraint(
                "ck_customer_credit_note_applications_amount",
                "amount > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CustomerCreditNoteId)
            .IsRequired();

        builder.Property(x => x.CustomerInvoiceId)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.AppliedAtUtc)
            .IsRequired();

        builder.HasIndex(x => x.CustomerCreditNoteId);

        builder.HasIndex(x => x.CustomerInvoiceId);

        builder.HasIndex(x => new
        {
            x.CustomerCreditNoteId,
            x.CustomerInvoiceId
        }).IsUnique();
    }
}