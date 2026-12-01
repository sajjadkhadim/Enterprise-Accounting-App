using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.Statements.Entities;

public sealed class BankStatementExceptionAgingSettings : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public int WarningAfterDays { get; private set; }
    public int CriticalAfterDays { get; private set; }
    public int OverdueAfterDays { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private BankStatementExceptionAgingSettings()
    {
    }

    public BankStatementExceptionAgingSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        int warningAfterDays = 3,
        int criticalAfterDays = 7,
        int overdueAfterDays = 14)
        : base(tenantId)
    {
        Validate(companyId, accountingBookId,
            warningAfterDays, criticalAfterDays, overdueAfterDays);

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        WarningAfterDays = warningAfterDays;
        CriticalAfterDays = criticalAfterDays;
        OverdueAfterDays = overdueAfterDays;

        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void UpdateThresholds(
        int warningAfterDays,
        int criticalAfterDays,
        int overdueAfterDays)
    {
        Validate(CompanyId, AccountingBookId,
            warningAfterDays, criticalAfterDays, overdueAfterDays);

        WarningAfterDays = warningAfterDays;
        CriticalAfterDays = criticalAfterDays;
        OverdueAfterDays = overdueAfterDays;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void Validate(
        Guid companyId,
        Guid accountingBookId,
        int warningAfterDays,
        int criticalAfterDays,
        int overdueAfterDays)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (warningAfterDays < 1)
            throw new ArgumentOutOfRangeException(
                nameof(warningAfterDays), "Warning threshold must be at least one day.");

        if (criticalAfterDays <= warningAfterDays)
            throw new ArgumentException(
                "Critical threshold must be greater than warning threshold.");

        if (overdueAfterDays <= criticalAfterDays)
            throw new ArgumentException(
                "Overdue threshold must be greater than critical threshold.");
    }
}