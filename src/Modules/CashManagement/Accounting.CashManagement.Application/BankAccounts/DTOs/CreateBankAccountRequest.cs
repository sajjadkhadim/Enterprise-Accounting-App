using Accounting.CashManagement.Domain.BankAccounts.Enums;

namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record CreateBankAccountRequest(
    Guid AccountingBookId,
    Guid GeneralLedgerAccountId,
    string AccountName,
    string? BankName,
    string? BankBranch,
    string? AccountNumber,
    string? Iban,
    string? SwiftCode,
    string CurrencyCode,
    BankAccountType AccountType,
    DateOnly? OpeningDate,
    decimal OpeningBalance);