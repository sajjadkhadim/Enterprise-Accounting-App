
using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Domain.Transfers.Entities;

public sealed class FixedAssetTransfer
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public Guid FromCompanyId { get; private set; }
    public Guid ToCompanyId { get; private set; }

    public Guid? FromAccountingBookId { get; private set; }
    public Guid? ToAccountingBookId { get; private set; }
    public Guid? ToCategoryId { get; private set; }

    public DateOnly TransferDate { get; private set; }
    public string? Reason { get; private set; }

    public FixedAssetTransferStatus Status { get; private set; }

    // Legacy reference retained for backward compatibility.
    public Guid? JournalEntryId { get; private set; }

    // Original transfer journals.
    public Guid? SourceJournalEntryId { get; private set; }
    public Guid? DestinationJournalEntryId { get; private set; }

    // Reversal journals.
    public Guid? SourceReversalJournalEntryId { get; private set; }
    public Guid? DestinationReversalJournalEntryId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }
    public DateTime? ReversedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }

    private FixedAssetTransfer() { }

    public FixedAssetTransfer(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        Guid fromCompanyId,
        Guid toCompanyId,
        DateOnly transferDate,
        Guid? fromAccountingBookId = null,
        Guid? toAccountingBookId = null,
        Guid? toCategoryId = null,
        string? reason = null)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        if (fromCompanyId == Guid.Empty || toCompanyId == Guid.Empty)
            throw new ArgumentException(
                "Source and destination companies are required.");

        if (fromCompanyId == toCompanyId)
            throw new ArgumentException(
                "Source and destination companies must be different.");

        if (fromAccountingBookId == Guid.Empty ||
            toAccountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book IDs cannot be empty.");

        if (fromAccountingBookId.HasValue !=
            toAccountingBookId.HasValue)
            throw new ArgumentException(
                "Both accounting book IDs must be provided for a book transfer.");

        if (!toCategoryId.HasValue || toCategoryId.Value == Guid.Empty)
            throw new ArgumentException(
                "Destination fixed asset category is required.");

        if (transferDate == default)
            throw new ArgumentException("Transfer date is required.");

        if (!string.IsNullOrWhiteSpace(reason) &&
            reason.Trim().Length > 500)
            throw new ArgumentException(
                "Transfer reason cannot exceed 500 characters.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;

        FromCompanyId = fromCompanyId;
        ToCompanyId = toCompanyId;

        FromAccountingBookId = fromAccountingBookId;
        ToAccountingBookId = toAccountingBookId;
        ToCategoryId = toCategoryId;

        TransferDate = transferDate;
        Reason = string.IsNullOrWhiteSpace(reason)
            ? null
            : reason.Trim();

        Status = FixedAssetTransferStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Post(
        Guid sourceJournalEntryId,
        Guid destinationJournalEntryId)
    {
        if (Status != FixedAssetTransferStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transfers can be posted.");

        if (sourceJournalEntryId == Guid.Empty ||
            destinationJournalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Both transfer journal entry IDs are required.");

        if (sourceJournalEntryId == destinationJournalEntryId)
            throw new ArgumentException(
                "Source and destination journals must be different.");

        SourceJournalEntryId = sourceJournalEntryId;
        DestinationJournalEntryId = destinationJournalEntryId;

        // Preserve the legacy reference as the source journal.
        JournalEntryId = sourceJournalEntryId;

        Status = FixedAssetTransferStatus.Posted;
        PostedAtUtc = DateTime.UtcNow;
    }

    public void Reverse(
        Guid sourceReversalJournalEntryId,
        Guid destinationReversalJournalEntryId)
    {
        if (Status != FixedAssetTransferStatus.Posted)
            throw new InvalidOperationException(
                "Only posted transfers can be reversed.");

        if (sourceReversalJournalEntryId == Guid.Empty ||
            destinationReversalJournalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Both reversal journal entry IDs are required.");

        if (sourceReversalJournalEntryId ==
                destinationReversalJournalEntryId)
            throw new ArgumentException(
                "Source and destination reversal journals must be different.");

        SourceReversalJournalEntryId = sourceReversalJournalEntryId;
        DestinationReversalJournalEntryId =
            destinationReversalJournalEntryId;

        Status = FixedAssetTransferStatus.Reversed;
        ReversedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != FixedAssetTransferStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transfers can be cancelled.");

        Status = FixedAssetTransferStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
    }

    public void UpdateDestinationCategory(Guid toCategoryId)
    {
        if (Status != FixedAssetTransferStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transfers can be updated.");

        if (toCategoryId == Guid.Empty)
            throw new ArgumentException(
                "Destination asset category is required.");

        ToCategoryId = toCategoryId;
    }
}
