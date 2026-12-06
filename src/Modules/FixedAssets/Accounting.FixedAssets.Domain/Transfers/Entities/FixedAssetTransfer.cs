
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Domain.Transfers.Entities;

public sealed class FixedAssetTransfer : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public Guid FromCompanyId { get; private set; }
    public Guid ToCompanyId { get; private set; }

    public Guid? FromAccountingBookId { get; private set; }
    public Guid? ToAccountingBookId { get; private set; }

    public Guid? FromCategoryId { get; private set; }
    public Guid? ToCategoryId { get; private set; }

    public DateOnly TransferDate { get; private set; }
    public string? Reason { get; private set; }

    public FixedAssetTransferValuationMethod ValuationMethod { get; private set; }
    public decimal? TransferValue { get; private set; }

    public FixedAssetTransferStatus Status { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public Guid? SourceJournalEntryId { get; private set; }
    public Guid? DestinationJournalEntryId { get; private set; }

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
        string? reason = null,
        Guid? fromCategoryId = null,
        FixedAssetTransferValuationMethod valuationMethod =
            FixedAssetTransferValuationMethod.NetBookValue,
        decimal? transferValue = null)
        : base(tenantId)
    {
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

        if (fromAccountingBookId.HasValue != toAccountingBookId.HasValue)
            throw new ArgumentException(
                "Both accounting book IDs must be provided for a book transfer.");

        if (!toCategoryId.HasValue || toCategoryId.Value == Guid.Empty)
            throw new ArgumentException(
                "Destination fixed asset category is required.");

        if (fromCategoryId == Guid.Empty)
            throw new ArgumentException(
                "Source fixed asset category cannot be empty.");

        if (transferDate == default)
            throw new ArgumentException("Transfer date is required.");

        if (!string.IsNullOrWhiteSpace(reason) &&
            reason.Trim().Length > 500)
            throw new ArgumentException(
                "Transfer reason cannot exceed 500 characters.");

        ValidateValuation(valuationMethod, transferValue);

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;

        FromCompanyId = fromCompanyId;
        ToCompanyId = toCompanyId;

        FromAccountingBookId = fromAccountingBookId;
        ToAccountingBookId = toAccountingBookId;

        FromCategoryId = fromCategoryId;
        ToCategoryId = toCategoryId;

        TransferDate = transferDate;
        Reason = string.IsNullOrWhiteSpace(reason)
            ? null
            : reason.Trim();

        ValuationMethod = valuationMethod;
        TransferValue = NormalizeTransferValue(transferValue);

        Status = FixedAssetTransferStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateValuation(
        FixedAssetTransferValuationMethod valuationMethod,
        decimal? transferValue)
    {
        if (Status != FixedAssetTransferStatus.Draft &&
            Status != FixedAssetTransferStatus.Rejected)
        {
            throw new InvalidOperationException(
                "Only draft or rejected transfers can be modified.");
        }

        ValidateValuation(valuationMethod, transferValue);

        ValuationMethod = valuationMethod;
        TransferValue = NormalizeTransferValue(transferValue);

        if (Status == FixedAssetTransferStatus.Rejected)
            Status = FixedAssetTransferStatus.Draft;
    }

    private static void ValidateValuation(
        FixedAssetTransferValuationMethod valuationMethod,
        decimal? transferValue)
    {
        if (!Enum.IsDefined(valuationMethod))
            throw new ArgumentException(
                "Invalid transfer valuation method.");

        if (valuationMethod == FixedAssetTransferValuationMethod.NetBookValue)
        {
            if (transferValue.HasValue)
                throw new ArgumentException(
                    "Transfer value must not be provided when using net book value.");

            return;
        }

        if (!transferValue.HasValue || transferValue.Value <= 0)
            throw new ArgumentException(
                "A positive transfer value is required for the selected valuation method.");

        if (decimal.Round(transferValue.Value, 2) <= 0)
            throw new ArgumentException(
                "Transfer value must be greater than zero after rounding.");
    }

    private static decimal? NormalizeTransferValue(decimal? value)
    {
        return value.HasValue
            ? decimal.Round(value.Value, 2, MidpointRounding.AwayFromZero)
            : null;
    }

    public void SubmitForApproval()
    {
        if (Status != FixedAssetTransferStatus.Draft)
            throw new InvalidOperationException(
                "Only draft transfers can be submitted for approval.");

        Status = FixedAssetTransferStatus.PendingApproval;
    }

    public void Approve()
    {
        if (Status != FixedAssetTransferStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only transfers pending approval can be approved.");

        Status = FixedAssetTransferStatus.Approved;
    }

    public void Reject(string reason)
    {
        if (Status != FixedAssetTransferStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only transfers pending approval can be rejected.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException(
                "A rejection reason is required.");

        if (reason.Trim().Length > 1000)
            throw new ArgumentException(
                "Rejection reason cannot exceed 1000 characters.");

        Status = FixedAssetTransferStatus.Rejected;
    }

    public void Post(
        Guid sourceJournalEntryId,
        Guid destinationJournalEntryId)
    {
        if (Status != FixedAssetTransferStatus.Approved)
            throw new InvalidOperationException(
                "Only approved transfers can be posted.");

        if (sourceJournalEntryId == Guid.Empty ||
            destinationJournalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Both transfer journal entry IDs are required.");

        if (sourceJournalEntryId == destinationJournalEntryId)
            throw new ArgumentException(
                "Source and destination journals must be different.");

        SourceJournalEntryId = sourceJournalEntryId;
        DestinationJournalEntryId = destinationJournalEntryId;
        JournalEntryId = sourceJournalEntryId;

        Status = FixedAssetTransferStatus.Posted;
        PostedAtUtc = DateTime.UtcNow;
    }

    public void PostWithoutJournalEntries()
    {
        if (Status != FixedAssetTransferStatus.Approved)
            throw new InvalidOperationException(
                "Only approved transfers can be posted.");

        if (SourceJournalEntryId.HasValue ||
            DestinationJournalEntryId.HasValue ||
            JournalEntryId.HasValue)
        {
            throw new InvalidOperationException(
                "Journal references already exist for this transfer.");
        }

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

        if (!SourceJournalEntryId.HasValue ||
            !DestinationJournalEntryId.HasValue)
        {
            throw new InvalidOperationException(
                "This transfer has no original journal entries. Use ReverseWithoutJournalEntries.");
        }

        SourceReversalJournalEntryId = sourceReversalJournalEntryId;
        DestinationReversalJournalEntryId =
            destinationReversalJournalEntryId;

        Status = FixedAssetTransferStatus.Reversed;
        ReversedAtUtc = DateTime.UtcNow;
    }

    public void ReverseWithoutJournalEntries()
    {
        if (Status != FixedAssetTransferStatus.Posted)
            throw new InvalidOperationException(
                "Only posted transfers can be reversed.");

        if (SourceJournalEntryId.HasValue ||
            DestinationJournalEntryId.HasValue ||
            JournalEntryId.HasValue)
        {
            throw new InvalidOperationException(
                "This transfer has journal entries and requires journal-based reversal.");
        }

        Status = FixedAssetTransferStatus.Reversed;
        ReversedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != FixedAssetTransferStatus.Draft &&
            Status != FixedAssetTransferStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only draft or pending approval transfers can be cancelled.");

        Status = FixedAssetTransferStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
    }

    public void UpdateDestinationCategory(Guid toCategoryId)
    {
        if (Status != FixedAssetTransferStatus.Draft &&
            Status != FixedAssetTransferStatus.Rejected)
        {
            throw new InvalidOperationException(
                "Only draft or rejected transfers can be modified.");
        }

        if (toCategoryId == Guid.Empty)
            throw new ArgumentException(
                "Destination category is required.");

        ToCategoryId = toCategoryId;

        if (Status == FixedAssetTransferStatus.Rejected)
            Status = FixedAssetTransferStatus.Draft;
    }
}
