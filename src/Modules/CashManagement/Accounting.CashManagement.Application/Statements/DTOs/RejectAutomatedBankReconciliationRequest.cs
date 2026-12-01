namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record RejectAutomatedBankReconciliationRequest(
    Guid CandidateId,
    string CandidateType,
    string Reason);