using Accounting.CashManagement.Domain.Statements.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class AutomatedBankReconciliationAuditLogConfiguration
    : IEntityTypeConfiguration<AutomatedBankReconciliationAuditLog>
{
    public void Configure(
        EntityTypeBuilder<AutomatedBankReconciliationAuditLog> builder)
    {
        builder.ToTable("automated_bank_reconciliation_audit_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.AccountingBookId).IsRequired();

        builder.Property(x => x.BankStatementId).IsRequired();
        builder.Property(x => x.BankStatementLineId).IsRequired();

        builder.Property(x => x.CandidateId).IsRequired();

        builder.Property(x => x.CandidateType)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.CandidateNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ConfidenceScore).IsRequired();

        builder.Property(x => x.Action)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(500);

        builder.Property(x => x.PerformedByUserId).IsRequired();
        builder.Property(x => x.PerformedAtUtc).IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.BankStatementLineId,
            x.PerformedAtUtc
        })
        .HasDatabaseName("ix_automated_reconciliation_audit_line");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.BankStatementId
        })
        .HasDatabaseName("ix_automated_reconciliation_audit_statement");
    }
}