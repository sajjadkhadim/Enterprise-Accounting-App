using Accounting.CashManagement.Domain.BankAccounts.Enums;

namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountListResponse(
    Guid Id,
    Guid AccountingBookId,
    Guid GeneralLedgerAccountId,
    string AccountName,
    string? BankName,
    string? AccountNumber,
    string? Iban,
    string CurrencyCode,
    BankAccountType AccountType,
    BankAccountStatus Status,
    decimal OpeningBalance);