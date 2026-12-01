
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.BankAccounts.Entities;

public sealed class BankAccount : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid GeneralLedgerAccountId { get; private set; }

    public string AccountName { get; private set; } = string.Empty;
    public string? BankName { get; private set; }
    public string? BankBranch { get; private set; }
    public string? AccountNumber { get; private set; }
    public string? Iban { get; private set; }
    public string? SwiftCode { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public BankAccountType AccountType { get; private set; }
    public BankAccountStatus Status { get; private set; }

    public DateOnly? OpeningDate { get; private set; }
    public decimal OpeningBalance { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private BankAccount()
    {
    }

    public BankAccount(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid generalLedgerAccountId,
        string accountName,
        string? bankName,
        string? bankBranch,
        string? accountNumber,
        string? iban,
        string? swiftCode,
        string currencyCode,
        BankAccountType accountType,
        DateOnly? openingDate = null,
        decimal openingBalance = 0)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (generalLedgerAccountId == Guid.Empty)
            throw new ArgumentException("General ledger account ID is required.");

        if (string.IsNullOrWhiteSpace(accountName))
            throw new ArgumentException("Account name is required.");

        if (accountName.Trim().Length > 200)
            throw new ArgumentException("Account name cannot exceed 200 characters.");

        if (currencyCode?.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain exactly 3 characters.");

        if (!Enum.IsDefined(accountType))
            throw new ArgumentException("Invalid bank account type.");

        if (openingBalance < 0)
            throw new ArgumentException("Opening balance cannot be negative.");

        if (openingDate is null && openingBalance != 0)
            throw new ArgumentException("Opening date is required when opening balance is non-zero.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        GeneralLedgerAccountId = generalLedgerAccountId;

        AccountName = accountName.Trim();
        BankName = NormalizeOptional(bankName);
        BankBranch = NormalizeOptional(bankBranch);
        AccountNumber = NormalizeOptional(accountNumber);
        Iban = NormalizeOptional(iban);
        SwiftCode = NormalizeOptional(swiftCode);

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();

        AccountType = accountType;
        Status = BankAccountStatus.Active;

        OpeningDate = openingDate;
        OpeningBalance = Math.Round(openingBalance, 2);

        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string accountName,
        string? bankName,
        string? bankBranch,
        string? accountNumber,
        string? iban,
        string? swiftCode)
    {
        if (Status == BankAccountStatus.Closed)
            throw new InvalidOperationException("A closed bank account cannot be updated.");

        if (string.IsNullOrWhiteSpace(accountName))
            throw new ArgumentException("Account name is required.");

        if (accountName.Trim().Length > 200)
            throw new ArgumentException("Account name cannot exceed 200 characters.");

        AccountName = accountName.Trim();
        BankName = NormalizeOptional(bankName);
        BankBranch = NormalizeOptional(bankBranch);
        AccountNumber = NormalizeOptional(accountNumber);
        Iban = NormalizeOptional(iban);
        SwiftCode = NormalizeOptional(swiftCode);
    }

    public void ChangeGeneralLedgerAccount(Guid generalLedgerAccountId)
    {
        if (Status == BankAccountStatus.Closed)
            throw new InvalidOperationException("A closed bank account cannot be updated.");

        if (generalLedgerAccountId == Guid.Empty)
            throw new ArgumentException("General ledger account ID is required.");

        GeneralLedgerAccountId = generalLedgerAccountId;
    }

    public void Activate()
    {
        ChangeStatus(BankAccountStatus.Active);
    }

    public void Deactivate()
    {
        ChangeStatus(BankAccountStatus.Inactive);
    }

    public void Close()
    {
        ChangeStatus(BankAccountStatus.Closed);
    }

    public void ChangeStatus(BankAccountStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentException("Invalid bank account status.");

        if (Status == status)
            return;

        if (Status == BankAccountStatus.Closed)
            throw new InvalidOperationException(
                "A closed bank account cannot be reactivated or changed.");

        if (status == BankAccountStatus.Inactive &&
            Status != BankAccountStatus.Active)
        {
            throw new InvalidOperationException(
                "Only an active bank account can be deactivated.");
        }

        if (status == BankAccountStatus.Active &&
            Status != BankAccountStatus.Inactive)
        {
            throw new InvalidOperationException(
                "Only an inactive bank account can be activated.");
        }

        Status = status;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
