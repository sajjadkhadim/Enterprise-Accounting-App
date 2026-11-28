
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsPayable.Infrastructure.Configurations;

public sealed class SupplierCreditNoteConfiguration
    : IEntityTypeConfiguration<SupplierCreditNote>
{
    public void Configure(EntityTypeBuilder<SupplierCreditNote> builder)
    {
        builder.ToTable("supplier_credit_notes", table =>
        {
            table.HasCheckConstraint(
                "ck_supplier_credit_notes_currency_code",
                "char_length(currency_code) = 3");

            table.HasCheckConstraint(
                "ck_supplier_credit_notes_credit_note_number",
                "length(trim(credit_note_number)) > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .IsRequired();

        builder.Property(x => x.CreditNoteNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.SupplierReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.CreditNoteDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.JournalEntryId)
            .IsRequired(false);

        builder.Ignore(x => x.Subtotal);
        builder.Ignore(x => x.TaxTotal);
        builder.Ignore(x => x.TotalAmount);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.SupplierCreditNoteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.CreditNoteNumber
        })
            .IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SupplierId,
            x.CreditNoteDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.AccountingBookId,
            x.Status
        });

        builder.HasIndex(x => new { x.TenantId, x.JournalEntryId })
            .IsUnique()
            .HasFilter("journal_entry_id IS NOT NULL");
    }
}

