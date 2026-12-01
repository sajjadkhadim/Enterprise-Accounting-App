namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record AutomatedBankReconciliationCandidateResponse(
    Guid CandidateId,
    string CandidateType,
    string CandidateNumber,
    string? Reference,
    string Description,
    DateOnly TransactionDate,
    decimal Amount,
    string CurrencyCode,
    string Direction,
    int ConfidenceScore,
    string MatchExplanation);