namespace Accounting.CashManagement.Application.Statements.DTOs;

public sealed record AddBankStatementLineRequest(
    int LineNumber,
    DateOnly TransactionDate,
    DateOnly? ValueDate,
    string Description,
    string? Reference,
    decimal Debit,
    decimal Credit,
    string CurrencyCode);