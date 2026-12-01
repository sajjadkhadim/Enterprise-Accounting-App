
namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountStatusAuditLogResponse(
    Guid Id,
    Guid BankAccountId,
    string AccountName,
    int PreviousStatus,
    int NewStatus,
    Guid PerformedByUserId,
    DateTime PerformedAtUtc,
    string? Comments);
