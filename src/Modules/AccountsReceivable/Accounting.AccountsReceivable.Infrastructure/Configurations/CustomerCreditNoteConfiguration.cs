
using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public sealed class CustomerCreditNoteConfiguration
    : IEntityTypeConfiguration<CustomerCreditNote>
{
    public void Configure(EntityTypeBuilder<CustomerCreditNote> builder)
    {
        builder.ToTable("customer_credit_notes", table =>
        {
            table.HasCheckConstraint(
                "ck_customer_credit_notes_credit_note_number",
                "length(trim(credit_note_number)) > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.CustomerId)
            .IsRequired();

        builder.Property(x => x.CreditNoteNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CustomerReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.CreditNoteDate)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.JournalEntryId);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Ignore(x => x.Subtotal);
        builder.Ignore(x => x.TaxTotal);
        builder.Ignore(x => x.TotalAmount);
        builder.Ignore(x => x.AppliedAmount);
        builder.Ignore(x => x.UnappliedAmount);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.CustomerCreditNoteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Lines)
            .HasField("_lines")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Applications)
            .WithOne()
            .HasForeignKey(x => x.CustomerCreditNoteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(x => x.Applications)
            .HasField("_applications")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CreditNoteNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CustomerId,
            x.CreditNoteDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.AccountingBookId,
            x.Status
        });

        builder.HasIndex(x => x.JournalEntryId)
            .IsUnique()
            .HasFilter("journal_entry_id IS NOT NULL");
    }
}
