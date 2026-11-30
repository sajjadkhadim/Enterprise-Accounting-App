using Accounting.CashManagement.Domain.BankAccounts.Enums;

namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record BankAccountResponse(
    Guid Id,
    Guid CompanyId,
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
    BankAccountStatus Status,
    DateOnly? OpeningDate,
    decimal OpeningBalance,
    DateTime CreatedAtUtc);