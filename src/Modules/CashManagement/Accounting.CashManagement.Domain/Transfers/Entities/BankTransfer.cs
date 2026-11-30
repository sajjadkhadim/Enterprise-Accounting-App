
using Accounting.CashManagement.Domain.Transfers.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.Transfers.Entities;

public sealed class BankTransfer : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid SourceBankAccountId { get; private set; }
    public Guid DestinationBankAccountId { get; private set; }

    public string TransferNumber { get; private set; }
    public string? Reference { get; private set; }
    public string Description { get; private set; }

    public DateOnly TransferDate { get; private set; }

    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; }

    public BankTransferStatus Status { get; private set; }

    public Guid? JournalEntryId { get; private set; }
    public Guid? ReversalJournalEntryId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private BankTransfer()
    {
        TransferNumber = string.Empty;
        Description = string.Empty;
        CurrencyCode = string.Empty;
    }

    public BankTransfer(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid sourceBankAccountId,
        Guid destinationBankAccountId,
        string transferNumber,
        string? reference,
        string description,
        DateOnly transferDate,
        decimal amount,
        string currencyCode)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (sourceBankAccountId == Guid.Empty)
            throw new ArgumentException("Source bank account is required.");

        if (destinationBankAccountId == Guid.Empty)
            throw new ArgumentException("Destination bank account is required.");

        if (sourceBankAccountId == destinationBankAccountId)
            throw new ArgumentException(
                "Source and destination accounts must be different.");

        if (string.IsNullOrWhiteSpace(transferNumber))
            throw new ArgumentException("Transfer number is required.");

        if (transferNumber.Trim().Length > 50)
            throw new ArgumentException("Transfer number cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        if (description.Trim().Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (reference?.Trim().Length > 100)
            throw new ArgumentException("Reference cannot exceed 100 characters.");

        if (amount <= 0)
            throw new ArgumentException("Transfer amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain 3 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        SourceBankAccountId = sourceBankAccountId;
        DestinationBankAccountId = destinationBankAccountId;

        TransferNumber = transferNumber.Trim();
        Reference = string.IsNullOrWhiteSpace(reference)
            ? null
            : reference.Trim();

        Description = description.Trim();
        TransferDate = transferDate;
        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();

        Status = BankTransferStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsPendingApproval(Guid journalEntryId)
    {
        if (Status != BankTransferStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transfers can be submitted for approval.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        JournalEntryId = journalEntryId;
        Status = BankTransferStatus.PendingApproval;
    }

    public void MarkAsPosted()
    {
        if (Status != BankTransferStatus.PendingApproval ||
            JournalEntryId is null)
            throw new InvalidOperationException(
                "Only submitted transfers can be posted.");

        Status = BankTransferStatus.Posted;
    }

    public void Void()
    {
        if (Status != BankTransferStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transfers can be voided.");

        Status = BankTransferStatus.Voided;
    }

    public void MarkAsReversed(Guid reversalJournalEntryId)
    {
        if (Status != BankTransferStatus.Posted)
            throw new InvalidOperationException(
                "Only posted transfers can be reversed.");

        if (reversalJournalEntryId == Guid.Empty)
            throw new ArgumentException("Reversal journal entry ID is required.");

        ReversalJournalEntryId = reversalJournalEntryId;
        Status = BankTransferStatus.Reversed;
    }
}
