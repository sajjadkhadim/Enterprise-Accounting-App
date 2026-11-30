
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.Transfers.Entities;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankTransferConfiguration
    : IEntityTypeConfiguration<BankTransfer>
{
    public void Configure(EntityTypeBuilder<BankTransfer> builder)
    {
        builder.ToTable("bank_transfers", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_transfers_amount_positive",
                "amount > 0");

            table.HasCheckConstraint(
                "ck_bank_transfers_currency_code_length",
                "char_length(currency_code) = 3");

            table.HasCheckConstraint(
                "ck_bank_transfers_different_accounts",
                "source_bank_account_id <> destination_bank_account_id");
        });

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TransferNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.Reference)
            .HasMaxLength(100);

        builder.Property(t => t.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(t => t.TransferDate)
            .IsRequired();

        builder.Property(t => t.Amount)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(t => t.CurrencyCode)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(t => t.CreatedAtUtc)
            .IsRequired();

        // builder.Ignore(t => t.DomainEvents);

        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(t => new
            {
                t.TenantId,
                t.CompanyId,
                t.AccountingBookId,
                t.SourceBankAccountId
            })
            .HasPrincipalKey(a => new
            {
                a.TenantId,
                a.CompanyId,
                a.AccountingBookId,
                a.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(t => new
            {
                t.TenantId,
                t.CompanyId,
                t.AccountingBookId,
                t.DestinationBankAccountId
            })
            .HasPrincipalKey(a => new
            {
                a.TenantId,
                a.CompanyId,
                a.AccountingBookId,
                a.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<JournalEntry>()
            .WithMany()
            .HasForeignKey(t => new
            {
                t.TenantId,
                t.CompanyId,
                t.AccountingBookId,
                t.JournalEntryId
            })
            .HasPrincipalKey(j => new
            {
                j.TenantId,
                j.CompanyId,
                j.AccountingBookId,
                j.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<JournalEntry>()
            .WithMany()
            .HasForeignKey(t => new
            {
                t.TenantId,
                t.CompanyId,
                t.AccountingBookId,
                t.ReversalJournalEntryId
            })
            .HasPrincipalKey(j => new
            {
                j.TenantId,
                j.CompanyId,
                j.AccountingBookId,
                j.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new
            {
                t.TenantId,
                t.CompanyId,
                t.AccountingBookId,
                t.TransferNumber
            })
            .IsUnique();

        builder.HasIndex(t => new
        {
            t.TenantId,
            t.CompanyId,
            t.AccountingBookId,
            t.TransferDate
        });

        builder.HasIndex(t => new
        {
            t.TenantId,
            t.SourceBankAccountId,
            t.TransferDate
        });

        builder.HasIndex(t => new
        {
            t.TenantId,
            t.DestinationBankAccountId,
            t.TransferDate
        });

        builder.HasIndex(t => new
            {
                t.TenantId,
                t.JournalEntryId
            })
            .IsUnique()
            .HasFilter("journal_entry_id IS NOT NULL");

        builder.HasIndex(t => new
            {
                t.TenantId,
                t.ReversalJournalEntryId
            })
            .IsUnique()
            .HasFilter("reversal_journal_entry_id IS NOT NULL");
    }
}
