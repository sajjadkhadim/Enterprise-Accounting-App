namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record MatchBankStatementLineRequest(
    Guid? CashTransactionId,
    Guid? BankTransferId,
    Guid? SupplierPaymentId = null);