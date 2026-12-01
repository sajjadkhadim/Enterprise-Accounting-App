
using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.BankAccounts.Entities;

public sealed class BankAccountStatusAuditLog : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid BankAccountId { get; private set; }

    public string AccountName { get; private set; } = string.Empty;
    public int PreviousStatus { get; private set; }
    public int NewStatus { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }
    public string? Comments { get; private set; }

    private BankAccountStatusAuditLog()
    {
    }

    public BankAccountStatusAuditLog(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string accountName,
        int previousStatus,
        int newStatus,
        Guid performedByUserId,
        string? comments = null)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (string.IsNullOrWhiteSpace(accountName))
            throw new ArgumentException("Account name is required.");

        if (accountName.Trim().Length > 200)
            throw new ArgumentException("Account name cannot exceed 200 characters.");

        if (previousStatus <= 0 || newStatus <= 0)
            throw new ArgumentException("Bank account statuses must be valid.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performed by user ID is required.");

        if (comments?.Length > 1000)
            throw new ArgumentException("Comments cannot exceed 1000 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankAccountId = bankAccountId;
        AccountName = accountName.Trim();
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
        Comments = string.IsNullOrWhiteSpace(comments)
            ? null
            : comments.Trim();
    }
}
