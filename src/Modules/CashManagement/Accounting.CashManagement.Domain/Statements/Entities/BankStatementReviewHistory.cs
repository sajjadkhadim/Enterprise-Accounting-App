using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Domain.Statements.Entities;

public sealed class BankStatementReviewHistory
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid BankStatementId { get; private set; }

    public BankStatementReviewAction Action { get; private set; }

    public Guid? PreviousReviewerUserId { get; private set; }
    public Guid? NewReviewerUserId { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    public string? Reason { get; private set; }

    private BankStatementReviewHistory()
    {
    }

    public BankStatementReviewHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankStatementId,
        BankStatementReviewAction action,
        Guid performedByUserId,
        Guid? previousReviewerUserId = null,
        Guid? newReviewerUserId = null,
        string? reason = null)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankStatementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        if (!Enum.IsDefined(action))
            throw new ArgumentException("Review action is invalid.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performing user ID is required.");

        if (previousReviewerUserId == Guid.Empty)
            throw new ArgumentException("Previous reviewer ID is invalid.");

        if (newReviewerUserId == Guid.Empty)
            throw new ArgumentException("New reviewer ID is invalid.");

        if (reason?.Trim().Length > 500)
            throw new ArgumentException("Reason cannot exceed 500 characters.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankStatementId = bankStatementId;
        Action = action;
        PreviousReviewerUserId = previousReviewerUserId;
        NewReviewerUserId = newReviewerUserId;
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
    }
}