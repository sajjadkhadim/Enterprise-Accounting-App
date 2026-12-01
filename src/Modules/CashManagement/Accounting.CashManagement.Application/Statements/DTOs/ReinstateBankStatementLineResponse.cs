using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record ReinstateBankStatementLineResponse(
    Guid Id,
    Guid BankStatementId,
    int LineNumber,
    BankStatementLineStatus Status,
    string OriginalIgnoreReason,
    Guid OriginalResolvedByUserId,
    DateTime OriginalResolvedAtUtc,
    string ReinstatementReason,
    Guid ReinstatedByUserId,
    DateTime ReinstatedAtUtc);