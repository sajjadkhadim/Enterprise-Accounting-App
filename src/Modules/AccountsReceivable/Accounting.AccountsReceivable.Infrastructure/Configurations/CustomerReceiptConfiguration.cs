
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsReceivable.Infrastructure.Configurations;

public sealed class CustomerReceiptConfiguration
    : IEntityTypeConfiguration<CustomerReceipt>
{
    public void Configure(EntityTypeBuilder<CustomerReceipt> builder)
    {
        builder.ToTable("customer_receipts", table =>
        {
            table.HasCheckConstraint(
                "ck_customer_receipts_currency_code",
                "char_length(currency_code) = 3");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.CustomerId)
            .IsRequired();

        builder.Property(x => x.ReceiptNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ReceiptDate)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.BankAccountId)
            .IsRequired();

        builder.Property(x => x.ReceiptMethod)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.JournalEntryId);

        builder.Property(x => x.ReversalJournalEntryId);

        builder.Property(x => x.ReversedAtUtc);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Ignore(x => x.TotalAmount);

        builder.HasMany(x => x.Allocations)
            .WithOne()
            .HasForeignKey(x => x.CustomerReceiptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.ReceiptNumber
            })
            .IsUnique();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.CustomerId,
                x.ReceiptDate
            });

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.Status,
                x.ReceiptDate
            });

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.JournalEntryId
            })
            .IsUnique()
            .HasFilter("journal_entry_id IS NOT NULL");

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.ReversalJournalEntryId
            })
            .IsUnique()
            .HasFilter("reversal_journal_entry_id IS NOT NULL");
    }
}
