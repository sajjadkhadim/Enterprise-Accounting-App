
namespace Accounting.CashManagement.Application.BankAccounts.DTOs;

public sealed record UpdateBankAccountRequest(
    string AccountName,
    string? BankName,
    string? BankBranch,
    string? AccountNumber,
    string? Iban,
    string? SwiftCode,
    Guid? GeneralLedgerAccountId = null);
