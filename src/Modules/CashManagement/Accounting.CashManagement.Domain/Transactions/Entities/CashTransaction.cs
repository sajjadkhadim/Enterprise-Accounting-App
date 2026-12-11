using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.Transactions.Entities;

public sealed class CashTransaction : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid BankAccountId { get; private set; }
    public Guid CounterAccountId { get; private set; }

    public string TransactionNumber { get; private set; } = string.Empty;
    public string? Reference { get; private set; }
    public string Description { get; private set; } = string.Empty;

    public DateOnly TransactionDate { get; private set; }
    public CashTransactionType TransactionType { get; private set; }
    public CashTransactionStatus Status { get; private set; }

    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public Guid? JournalEntryId { get; private set; }
    public Guid? ReversalJournalEntryId { get; private set; }

    public string? SourceReferenceType { get; private set; }
    public Guid? SourceReferenceId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private CashTransaction() { }

    public CashTransaction(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        Guid counterAccountId,
        string transactionNumber,
        string? reference,
        string description,
        DateOnly transactionDate,
        CashTransactionType transactionType,
        decimal amount,
        string currencyCode)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (counterAccountId == Guid.Empty)
            throw new ArgumentException("Counter account ID is required.");

        if (bankAccountId == counterAccountId)
            throw new ArgumentException("Bank account and counter account must be different.");

        if (string.IsNullOrWhiteSpace(transactionNumber))
            throw new ArgumentException("Transaction number is required.");

        if (transactionNumber.Trim().Length > 50)
            throw new ArgumentException("Transaction number cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        if (description.Trim().Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (!Enum.IsDefined(transactionType))
            throw new ArgumentOutOfRangeException(nameof(transactionType));

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        // TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankAccountId = bankAccountId;
        CounterAccountId = counterAccountId;

        TransactionNumber = transactionNumber.Trim();
        Reference = string.IsNullOrWhiteSpace(reference) ? null : reference.Trim();
        Description = description.Trim();

        TransactionDate = transactionDate;
        TransactionType = transactionType;
        Status = CashTransactionStatus.Draft;

        Amount = decimal.Round(amount, 2);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();

        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsPendingApproval(Guid journalEntryId)
    {
        if (Status != CashTransactionStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transactions can be submitted for approval.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        JournalEntryId = journalEntryId;
        Status = CashTransactionStatus.PendingApproval;
    }

    public void MarkAsPosted()
    {
        if (Status != CashTransactionStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only transactions pending approval can be posted.");

        if (JournalEntryId is null)
            throw new InvalidOperationException(
                "A journal entry must exist before posting.");

        Status = CashTransactionStatus.Posted;
    }

    public void Void()
    {
        if (Status != CashTransactionStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transactions can be voided.");

        Status = CashTransactionStatus.Voided;
    }

    public void MarkAsReversed(Guid reversalJournalEntryId)
    {
        if (Status != CashTransactionStatus.Posted)
            throw new InvalidOperationException(
                "Only posted transactions can be reversed.");

        if (reversalJournalEntryId == Guid.Empty)
            throw new ArgumentException("Reversal journal entry ID is required.");

        ReversalJournalEntryId = reversalJournalEntryId;
        Status = CashTransactionStatus.Reversed;
    }

    public void SetSourceReference(string sourceReferenceType, Guid sourceReferenceId)
    {
        if (Status != CashTransactionStatus.Draft)
            throw new InvalidOperationException(
                "Source reference can only be set on draft transactions.");

        if (string.IsNullOrWhiteSpace(sourceReferenceType))
            throw new ArgumentException("Source reference type is required.");

        if (sourceReferenceType.Trim().Length > 100)
            throw new ArgumentException("Source reference type cannot exceed 100 characters.");

        if (sourceReferenceId == Guid.Empty)
            throw new ArgumentException("Source reference ID is required.");

        SourceReferenceType = sourceReferenceType.Trim();
        SourceReferenceId = sourceReferenceId;
    }
}