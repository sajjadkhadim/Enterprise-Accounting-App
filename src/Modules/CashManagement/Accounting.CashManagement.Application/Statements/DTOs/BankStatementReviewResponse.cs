using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record BankStatementReviewResponse(
    Guid BankStatementId,
    Guid AssignedReviewerUserId,
    Guid AssignedByUserId,
    DateTime AssignedAtUtc,
    BankStatementReviewStatus Status,
    Guid? SubmittedByUserId,
    DateTime? SubmittedAtUtc,
    Guid? ReviewedByUserId,
    DateTime? ReviewedAtUtc,
    string? RejectionReason);