using Accounting.CashManagement.Domain.Statements.Enums;

namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record MatchBankStatementLineResponse(
    Guid Id,
    Guid BankStatementId,
    int LineNumber,
    BankStatementLineStatus Status,
    Guid? CashTransactionId,
    Guid? BankTransferId,
    Guid? SupplierPaymentId);