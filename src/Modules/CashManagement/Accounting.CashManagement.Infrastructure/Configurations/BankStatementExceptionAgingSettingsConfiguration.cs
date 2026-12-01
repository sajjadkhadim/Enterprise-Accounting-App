using Accounting.CashManagement.Domain.Statements.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.CashManagement.Infrastructure.Configurations;

public sealed class BankStatementExceptionAgingSettingsConfiguration
    : IEntityTypeConfiguration<BankStatementExceptionAgingSettings>
{
    public void Configure(
        EntityTypeBuilder<BankStatementExceptionAgingSettings> builder)
    {
        builder.ToTable("bank_statement_exception_aging_settings", table =>
        {
            table.HasCheckConstraint(
                "ck_bank_statement_exception_aging_settings_thresholds",
                "\"warning_after_days\" >= 1 AND " +
                "\"critical_after_days\" > \"warning_after_days\" AND " +
                "\"overdue_after_days\" > \"critical_after_days\"");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.AccountingBookId)
            .IsRequired();

        builder.Property(x => x.WarningAfterDays)
            .IsRequired();

        builder.Property(x => x.CriticalAfterDays)
            .IsRequired();

        builder.Property(x => x.OverdueAfterDays)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new
            {
                x.TenantId,
                x.CompanyId,
                x.AccountingBookId
            })
            .IsUnique()
            .HasDatabaseName(
                "ux_bank_statement_exception_aging_settings_scope");
    }
}