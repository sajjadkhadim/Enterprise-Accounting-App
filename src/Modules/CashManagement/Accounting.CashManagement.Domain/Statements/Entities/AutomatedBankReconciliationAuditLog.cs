namespace Accounting.CashManagement.Domain.Statements.Entities;

public sealed class AutomatedBankReconciliationAuditLog
{
    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid BankStatementId { get; private set; }
    public Guid BankStatementLineId { get; private set; }

    public Guid CandidateId { get; private set; }
    public string CandidateType { get; private set; } = string.Empty;
    public string CandidateNumber { get; private set; } = string.Empty;

    public int ConfidenceScore { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? Reason { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    private AutomatedBankReconciliationAuditLog()
    {
    }

    public AutomatedBankReconciliationAuditLog(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankStatementId,
        Guid bankStatementLineId,
        Guid candidateId,
        string candidateType,
        string candidateNumber,
        int confidenceScore,
        string action,
        string? reason,
        Guid performedByUserId)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            bankStatementId == Guid.Empty ||
            bankStatementLineId == Guid.Empty ||
            candidateId == Guid.Empty ||
            performedByUserId == Guid.Empty)
            throw new ArgumentException("All entity and user IDs are required.");

        if (string.IsNullOrWhiteSpace(candidateType) ||
            candidateType.Trim().Length > 30)
            throw new ArgumentException("A valid candidate type is required.");

        if (string.IsNullOrWhiteSpace(candidateNumber) ||
            candidateNumber.Trim().Length > 100)
            throw new ArgumentException("A valid candidate number is required.");

        if (confidenceScore < 0 || confidenceScore > 100)
            throw new ArgumentOutOfRangeException(nameof(confidenceScore));

        if (string.IsNullOrWhiteSpace(action) ||
            action.Trim().Length > 20)
            throw new ArgumentException("A valid action is required.");

        if (reason?.Length > 500)
            throw new ArgumentException("Reason cannot exceed 500 characters.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankStatementId = bankStatementId;
        BankStatementLineId = bankStatementLineId;
        CandidateId = candidateId;
        CandidateType = candidateType.Trim();
        CandidateNumber = candidateNumber.Trim();
        ConfidenceScore = confidenceScore;
        Action = action.Trim();
        Reason = reason?.Trim();
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
    }
}  