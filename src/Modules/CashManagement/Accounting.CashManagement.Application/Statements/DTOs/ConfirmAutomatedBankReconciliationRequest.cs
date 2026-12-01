namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record ConfirmAutomatedBankReconciliationRequest(
    Guid CandidateId,
    string CandidateType);