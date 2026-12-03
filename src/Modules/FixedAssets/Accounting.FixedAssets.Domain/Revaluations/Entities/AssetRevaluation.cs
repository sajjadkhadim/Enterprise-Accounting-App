using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;

namespace Accounting.FixedAssets.Domain.Revaluations.Entities;

public sealed class AssetRevaluation : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public string ReferenceNumber { get; private set; } = string.Empty;
    public string Reason { get; private set; } = string.Empty;

    public AssetRevaluationType RevaluationType { get; private set; }
    public AssetRevaluationStatus Status { get; private set; }

    public DateOnly RevaluationDate { get; private set; }

    public decimal PreviousCarryingValue { get; private set; }
    public decimal NewCarryingValue { get; private set; }
    public decimal AdjustmentAmount { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public string? ValuationMethod { get; private set; }
    public string? ValuationReference { get; private set; }

    public Guid? JournalEntryId { get; private set; }
    public Guid? ReversalJournalEntryId { get; private set; }

    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Guid? ApprovedByUserId { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    public DateTime? PostedAtUtc { get; private set; }
    public DateTime? ReversedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }

    private AssetRevaluation()
    {
    }

    public AssetRevaluation(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        string referenceNumber,
        string reason,
        AssetRevaluationType revaluationType,
        DateOnly revaluationDate,
        decimal previousCarryingValue,
        decimal newCarryingValue,
        string currencyCode,
        Guid createdByUserId,
        string? valuationMethod = null,
        string? valuationReference = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Created by user ID is required.");

        if (!Enum.IsDefined(revaluationType))
            throw new ArgumentException("Invalid revaluation type.");

        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new ArgumentException("Reference number is required.");

        if (referenceNumber.Trim().Length > 50)
            throw new ArgumentException("Reference number cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required.");

        if (reason.Trim().Length > 1000)
            throw new ArgumentException("Reason cannot exceed 1000 characters.");

        if (previousCarryingValue < 0)
            throw new ArgumentOutOfRangeException(nameof(previousCarryingValue));

        if (newCarryingValue < 0)
            throw new ArgumentOutOfRangeException(nameof(newCarryingValue));

        if (previousCarryingValue == newCarryingValue)
            throw new ArgumentException(
                "New carrying value must differ from previous carrying value.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (valuationMethod?.Trim().Length > 100)
            throw new ArgumentException("Valuation method cannot exceed 100 characters.");

        if (valuationReference?.Trim().Length > 200)
            throw new ArgumentException("Valuation reference cannot exceed 200 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;

        ReferenceNumber = referenceNumber.Trim().ToUpperInvariant();
        Reason = reason.Trim();

        RevaluationType = revaluationType;
        Status = AssetRevaluationStatus.Draft;

        RevaluationDate = revaluationDate;

        PreviousCarryingValue = Math.Round(previousCarryingValue, 2);
        NewCarryingValue = Math.Round(newCarryingValue, 2);
        AdjustmentAmount = Math.Round(
            newCarryingValue - previousCarryingValue, 2);

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();

        ValuationMethod = string.IsNullOrWhiteSpace(valuationMethod)
            ? null
            : valuationMethod.Trim();

        ValuationReference = string.IsNullOrWhiteSpace(valuationReference)
            ? null
            : valuationReference.Trim();

        CreatedByUserId = createdByUserId;
        CreatedAtUtc = DateTime.UtcNow;

        ValidateAdjustmentDirection();
    }

    public void SubmitForApproval()
    {
        EnsureStatus(AssetRevaluationStatus.Draft);

        Status = AssetRevaluationStatus.PendingApproval;
    }

    public void Approve(Guid approvedByUserId)
    {
        EnsureStatus(AssetRevaluationStatus.PendingApproval);

        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException("Approver user ID is required.");

        if (approvedByUserId == CreatedByUserId)
            throw new InvalidOperationException(
                "The creator cannot approve their own revaluation.");

        ApprovedByUserId = approvedByUserId;
        ApprovedAtUtc = DateTime.UtcNow;

        Status = AssetRevaluationStatus.Approved;
    }

    public void Reject()
    {
        EnsureStatus(AssetRevaluationStatus.PendingApproval);

        Status = AssetRevaluationStatus.Rejected;
    }

    public void Revise(
        string reason,
        decimal newCarryingValue,
        string? valuationMethod,
        string? valuationReference)
    {
        if (Status != AssetRevaluationStatus.Rejected)
            throw new InvalidOperationException(
                "Only rejected revaluations can be revised.");

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000)
            throw new ArgumentException("A valid reason is required.");

        if (newCarryingValue < 0)
            throw new ArgumentOutOfRangeException(nameof(newCarryingValue));

        if (Math.Round(newCarryingValue, 2) == PreviousCarryingValue)
            throw new ArgumentException(
                "New carrying value must differ from previous carrying value.");

        if (valuationMethod?.Trim().Length > 100)
            throw new ArgumentException("Valuation method cannot exceed 100 characters.");

        if (valuationReference?.Trim().Length > 200)
            throw new ArgumentException("Valuation reference cannot exceed 200 characters.");

        Reason = reason.Trim();
        NewCarryingValue = Math.Round(newCarryingValue, 2);
        AdjustmentAmount = Math.Round(
            NewCarryingValue - PreviousCarryingValue, 2);

        ValuationMethod = string.IsNullOrWhiteSpace(valuationMethod)
            ? null
            : valuationMethod.Trim();

        ValuationReference = string.IsNullOrWhiteSpace(valuationReference)
            ? null
            : valuationReference.Trim();

        ApprovedByUserId = null;
        ApprovedAtUtc = null;

        Status = AssetRevaluationStatus.Draft;

        ValidateAdjustmentDirection();
    }

    public void AssociateJournalEntry(Guid journalEntryId)
    {
        EnsureStatus(AssetRevaluationStatus.Approved);

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already associated.");

        JournalEntryId = journalEntryId;
    }

    public void Post(Guid journalEntryId)
    {
        EnsureStatus(AssetRevaluationStatus.Approved);

        if (!JournalEntryId.HasValue ||
            JournalEntryId.Value != journalEntryId)
            throw new InvalidOperationException(
                "The associated journal entry does not match.");

        Status = AssetRevaluationStatus.Posted;
        PostedAtUtc = DateTime.UtcNow;
    }

    public void Reverse(Guid reversalJournalEntryId)
    {
        EnsureStatus(AssetRevaluationStatus.Posted);

        if (reversalJournalEntryId == Guid.Empty)
            throw new ArgumentException("Reversal journal entry ID is required.");

        if (ReversalJournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A reversal journal entry is already associated.");

        ReversalJournalEntryId = reversalJournalEntryId;
        ReversedAtUtc = DateTime.UtcNow;
        Status = AssetRevaluationStatus.Reversed;
    }

    public void Cancel()
    {
        if (Status != AssetRevaluationStatus.Draft &&
            Status != AssetRevaluationStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only draft or pending revaluations can be cancelled.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A revaluation with an associated journal cannot be cancelled.");

        Status = AssetRevaluationStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
    }

    private void ValidateAdjustmentDirection()
    {
        switch (RevaluationType)
        {
            case AssetRevaluationType.UpwardRevaluation:
            case AssetRevaluationType.ImpairmentReversal:
                if (AdjustmentAmount <= 0)
                    throw new ArgumentException(
                        "This revaluation type requires an increase in carrying value.");
                break;

            case AssetRevaluationType.DownwardRevaluation:
            case AssetRevaluationType.Impairment:
                if (AdjustmentAmount >= 0)
                    throw new ArgumentException(
                        "This revaluation type requires a decrease in carrying value.");
                break;
        }
    }

    private void EnsureStatus(AssetRevaluationStatus expectedStatus)
    {
        if (Status != expectedStatus)
            throw new InvalidOperationException(
                $"Revaluation must be in {expectedStatus} status.");
    }
}