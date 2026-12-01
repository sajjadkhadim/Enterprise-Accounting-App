namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record AutomatedBankReconciliationAuditResponse(
    Guid Id,
    Guid BankStatementId,
    Guid BankStatementLineId,
    Guid CandidateId,
    string CandidateType,
    string CandidateNumber,
    int ConfidenceScore,
    string Action,
    string? Reason,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc);