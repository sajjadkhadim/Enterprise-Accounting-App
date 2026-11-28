using Accounting.AccountsPayable.Domain.Payments.Entities;
using Accounting.AccountsPayable.Domain.Payments.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.AccountsPayable.Infrastructure.Payments.Configurations;

public class SupplierPaymentConfiguration
    : IEntityTypeConfiguration<SupplierPayment>
{
    public void Configure(EntityTypeBuilder<SupplierPayment> builder)
    {
        builder.ToTable("supplier_payments", table =>
        {
            table.HasCheckConstraint(
                "ck_supplier_payments_currency_code",
                "char_length(currency_code) = 3");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PaymentNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.PaymentDate)
            .IsRequired();

        builder.Property(x => x.PaymentMethod)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.JournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.ReversalJournalEntryId)
            .IsRequired(false);

        builder.Property(x => x.ReversedAtUtc)
            .IsRequired(false);

        builder.Ignore(x => x.TotalAmount);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.PaymentNumber
        })
        .IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.SupplierId,
            x.PaymentDate
        });

        builder.HasIndex(x => new { x.TenantId, x.JournalEntryId })
            .IsUnique()
            .HasFilter("journal_entry_id IS NOT NULL");

        builder.HasMany(x => x.Allocations)
            .WithOne()
            .HasForeignKey("SupplierPaymentId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.TenantId, x.ReversalJournalEntryId })
            .IsUnique()
            .HasFilter("reversal_journal_entry_id IS NOT NULL");

        builder.HasOne<Accounting.Domain.ChartOfAccounts.Entities.Account>()
            .WithMany()
            .HasForeignKey(x => x.BankAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}