
using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record IgnoreBankStatementLineResponse(
    Guid Id,
    Guid BankStatementId,
    int LineNumber,
    BankStatementLineStatus Status,
    string IgnoreReason,
    Guid ResolvedByUserId,
    DateTime ResolvedAtUtc);
