
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.Transactions.Entities;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Domain.Organization.Entities;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class CashTransactionConfiguration
    : IEntityTypeConfiguration<CashTransaction>
{
    public void Configure(EntityTypeBuilder<CashTransaction> builder)
    {
        builder.ToTable("cash_transactions", table =>
        {
            table.HasCheckConstraint(
                "ck_cash_transactions_amount",
                "amount > 0");

            table.HasCheckConstraint(
                "ck_cash_transactions_currency_code",
                "char_length(currency_code) = 3");
        });

        builder.HasKey(x => x.Id);

        // Company: same tenant.
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Accounting book: same tenant and company.
        builder.HasOne<AccountingBook>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Bank account: same tenant, company, and accounting book.
        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.BankAccountId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Counter account: same tenant.
        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CounterAccountId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Posting journal: same tenant, company, and accounting book.
        builder.HasOne<JournalEntry>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.JournalEntryId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Reversal journal: same tenant, company, and accounting book.
        builder.HasOne<JournalEntry>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.ReversalJournalEntryId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.TransactionNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Reference)
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.TransactionDate)
            .IsRequired();

        builder.Property(x => x.TransactionType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.SourceReferenceType)
            .HasMaxLength(100);

        builder.Property(x => x.SourceReferenceId);
        // builder.Ignore(x => x.DomainEvents);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.TransactionNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.TransactionDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.BankAccountId,
            x.TransactionDate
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

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.SourceReferenceType,
            x.SourceReferenceId
        });
    }
}
