namespace Accounting.CashManagement.Domain.Statements.Entities;

public sealed class BankStatementExceptionHistory
{
    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid BankStatementId { get; private set; }
    public Guid BankStatementLineId { get; private set; }

    public string Action { get; private set; } = string.Empty;
    public string Reason { get; private set; } = string.Empty;

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    private BankStatementExceptionHistory()
    {
    }

    public BankStatementExceptionHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankStatementId,
        Guid bankStatementLineId,
        string action,
        string reason,
        Guid performedByUserId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankStatementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        if (bankStatementLineId == Guid.Empty)
            throw new ArgumentException("Bank statement line ID is required.");

        if (string.IsNullOrWhiteSpace(action) || action.Trim().Length > 20)
            throw new ArgumentException("A valid action is required.");

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 500)
            throw new ArgumentException("A valid reason is required.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performing user ID is required.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankStatementId = bankStatementId;
        BankStatementLineId = bankStatementLineId;
        Action = action.Trim();
        Reason = reason.Trim();
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
    }
}