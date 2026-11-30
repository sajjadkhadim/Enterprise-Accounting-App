
using Accounting.CashManagement.Domain.Reconciliation.Entities;
using Accounting.CashManagement.Domain.Statements.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankReconciliationAuditLogConfiguration
    : IEntityTypeConfiguration<BankReconciliationAuditLog>
{
    public void Configure(
        EntityTypeBuilder<BankReconciliationAuditLog> builder)
    {
        builder.ToTable("bank_reconciliation_audit_logs", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_reconciliation_audit_logs_status",
                "previous_status > 0 AND new_status > 0");

            table.HasCheckConstraint(
                "ck_bank_reconciliation_audit_logs_action",
                "char_length(action) > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StatementNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Action)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.PreviousStatus)
            .IsRequired();

        builder.Property(x => x.NewStatus)
            .IsRequired();

        builder.Property(x => x.PerformedByUserId)
            .IsRequired();

        builder.Property(x => x.PerformedAtUtc)
            .IsRequired();

        builder.Property(x => x.OpeningBalance)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.StatementClosingBalance)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.CalculatedClosingBalance)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.Difference)
            .HasPrecision(19, 2)
            .IsRequired();

        builder.Property(x => x.BalanceDifferenceConfirmed)
            .IsRequired();

        builder.HasOne<BankStatement>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.BankStatementId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.BankStatementId,
            x.PerformedAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.PerformedByUserId
        });
    }
}
