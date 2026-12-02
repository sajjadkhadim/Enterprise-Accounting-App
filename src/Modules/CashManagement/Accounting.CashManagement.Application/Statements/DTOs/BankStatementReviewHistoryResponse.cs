using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementReviewHistoryResponse(
    Guid Id,
    BankStatementReviewAction Action,
    Guid? PreviousReviewerUserId,
    Guid? NewReviewerUserId,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc,
    string? Reason);