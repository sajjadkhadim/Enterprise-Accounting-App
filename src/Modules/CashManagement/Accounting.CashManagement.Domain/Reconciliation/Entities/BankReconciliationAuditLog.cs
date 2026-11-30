
namespace Accounting.CashManagement.Domain.Reconciliation.Entities;

public sealed class BankReconciliationAuditLog
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid BankStatementId { get; private set; }

    public string StatementNumber { get; private set; } = string.Empty;

    public string Action { get; private set; } = string.Empty;

    public int PreviousStatus { get; private set; }
    public int NewStatus { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    public decimal OpeningBalance { get; private set; }
    public decimal StatementClosingBalance { get; private set; }
    public decimal CalculatedClosingBalance { get; private set; }
    public decimal Difference { get; private set; }

    public bool BalanceDifferenceConfirmed { get; private set; }

    private BankReconciliationAuditLog()
    {
    }

    public BankReconciliationAuditLog(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankStatementId,
        string statementNumber,
        string action,
        int previousStatus,
        int newStatus,
        Guid performedByUserId,
        decimal openingBalance,
        decimal statementClosingBalance,
        decimal calculatedClosingBalance,
        decimal difference,
        bool balanceDifferenceConfirmed)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankStatementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performing user ID is required.");

        if (string.IsNullOrWhiteSpace(statementNumber))
            throw new ArgumentException("Statement number is required.");

        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Action is required.");

        if (action.Length > 50)
            throw new ArgumentException("Action cannot exceed 50 characters.");

        if (previousStatus <= 0 || newStatus <= 0)
            throw new ArgumentException("Valid statement statuses are required.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankStatementId = bankStatementId;
        StatementNumber = statementNumber.Trim();
        Action = action.Trim();
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
        OpeningBalance = openingBalance;
        StatementClosingBalance = statementClosingBalance;
        CalculatedClosingBalance = calculatedClosingBalance;
        Difference = difference;
        BalanceDifferenceConfirmed = balanceDifferenceConfirmed;
    }
}
