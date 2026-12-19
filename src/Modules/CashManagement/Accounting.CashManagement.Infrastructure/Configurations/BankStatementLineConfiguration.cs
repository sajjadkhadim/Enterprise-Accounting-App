
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Transactions.Entities;
using Accounting.CashManagement.Domain.Transfers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankStatementLineConfiguration
    : IEntityTypeConfiguration<BankStatementLine>
{
    public void Configure(EntityTypeBuilder<BankStatementLine> builder)
    {
        builder.ToTable("bank_statement_lines", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_statement_lines_amounts",
                "(debit > 0 AND credit = 0) OR (credit > 0 AND debit = 0)");

            table.HasCheckConstraint(
                "ck_bank_statement_lines_currency_code",
                "char_length(currency_code) = 3");

            table.HasCheckConstraint(
                "ck_bank_statement_lines_line_number",
                "line_number > 0");

            table.HasCheckConstraint(
                "ck_bank_statement_lines_ignore_reason",
                "(status <> 4) OR (ignore_reason IS NOT NULL AND length(trim(ignore_reason)) > 0)");

            table.HasCheckConstraint(
                "ck_bank_statement_lines_resolution",
                "(status <> 4) OR (resolved_by_user_id IS NOT NULL AND resolved_at_utc IS NOT NULL)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LineNumber)
            .IsRequired();

        builder.Property(x => x.TransactionDate)
            .IsRequired();

        builder.Property(x => x.ValueDate);

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Reference)
            .HasMaxLength(100);

        builder.Property(x => x.Debit)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.Credit)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.CurrencyCode)
            .HasColumnType("char(3)")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.IgnoreReason)
            .HasMaxLength(500);

        builder.Property(x => x.ResolvedByUserId);

        builder.Property(x => x.ResolvedAtUtc);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.BankTransferId)
            .HasColumnName("bank_transfer_id");

        builder.Property(x => x.SupplierPaymentId)
            .HasColumnName("supplier_payment_id");

        builder.HasOne<BankStatement>()
            .WithMany(x => x.Lines)
            .HasForeignKey(x => new { x.TenantId, x.BankStatementId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<CashTransaction>()
            .WithMany()
            .HasForeignKey(x => new { x.TenantId, x.CashTransactionId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<BankTransfer>()
            .WithMany()
            .HasForeignKey(x => new { x.TenantId, x.BankTransferId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.BankStatementId,
            x.LineNumber
        })
        .IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CashTransactionId
        })
        .IsUnique()
        .HasFilter("cash_transaction_id IS NOT NULL");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.SupplierPaymentId
        })
        .IsUnique()
        .HasFilter("supplier_payment_id IS NOT NULL");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.BankStatementId,
            x.Status
        });
    }
}
