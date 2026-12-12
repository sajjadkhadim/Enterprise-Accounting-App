
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Retirement.Enums;

namespace Accounting.FixedAssets.Domain.Retirement.Entities;

public sealed class FixedAssetRetirement : TenantEntity
{
    private FixedAssetRetirement() { }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public AssetRetirementReason Reason { get; private set; }
    public DateOnly RetirementDate { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal DecommissioningCost { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public string? EvidenceReference { get; private set; }
    public string? EvidenceFileName { get; private set; }

    public AssetRetirementStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    public Guid? CompletedByUserId { get; private set; }

    public FixedAssetRetirement(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        AssetRetirementReason reason,
        DateOnly retirementDate,
        string description,
        decimal decommissioningCost,
        string currencyCode,
        string? evidenceReference = null,
        string? evidenceFileName = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset is required.");

        if (!Enum.IsDefined(reason))
            throw new ArgumentException("Invalid retirement reason.");

        if (retirementDate == default)
            throw new ArgumentException("Retirement date is required.");

        if (string.IsNullOrWhiteSpace(description) || description.Length > 1000)
            throw new ArgumentException("Description is required and cannot exceed 1000 characters.");

        if (decommissioningCost < 0)
            throw new ArgumentException("Decommissioning cost cannot be negative.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (evidenceReference?.Length > 500)
            throw new ArgumentException("Evidence reference cannot exceed 500 characters.");

        if (evidenceFileName?.Length > 255)
            throw new ArgumentException("Evidence file name cannot exceed 255 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        Reason = reason;
        RetirementDate = retirementDate;
        Description = description.Trim();
        DecommissioningCost = decimal.Round(decommissioningCost, 2);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        EvidenceReference = evidenceReference?.Trim();
        EvidenceFileName = evidenceFileName?.Trim();

        Status = AssetRetirementStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        AssetRetirementReason reason,
        DateOnly retirementDate,
        string description,
        decimal decommissioningCost,
        string? evidenceReference,
        string? evidenceFileName)
    {
        if (Status != AssetRetirementStatus.Draft &&
            Status != AssetRetirementStatus.Rejected)
            throw new InvalidOperationException("Only draft or rejected retirements can be updated.");

        if (!Enum.IsDefined(reason))
            throw new ArgumentException("Invalid retirement reason.");

        if (retirementDate == default)
            throw new ArgumentException("Retirement date is required.");

        if (string.IsNullOrWhiteSpace(description) || description.Length > 1000)
            throw new ArgumentException("Description is required and cannot exceed 1000 characters.");

        if (decommissioningCost < 0)
            throw new ArgumentException("Decommissioning cost cannot be negative.");

        if (evidenceReference?.Length > 500)
            throw new ArgumentException("Evidence reference cannot exceed 500 characters.");

        if (evidenceFileName?.Length > 255)
            throw new ArgumentException("Evidence file name cannot exceed 255 characters.");

        Reason = reason;
        RetirementDate = retirementDate;
        Description = description.Trim();
        DecommissioningCost = decimal.Round(decommissioningCost, 2);
        EvidenceReference = evidenceReference?.Trim();
        EvidenceFileName = evidenceFileName?.Trim();

        RejectionReason = null;
        RejectedAtUtc = null;
    }

    public void Submit()
    {
        if (Status != AssetRetirementStatus.Draft &&
            Status != AssetRetirementStatus.Rejected)
            throw new InvalidOperationException("Only draft or rejected retirements can be submitted.");

        Status = AssetRetirementStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
        RejectionReason = null;
        RejectedAtUtc = null;
    }

    public void Approve()
    {
        if (Status != AssetRetirementStatus.Submitted)
            throw new InvalidOperationException("Only submitted retirements can be approved.");

        Status = AssetRetirementStatus.Approved;
        ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (Status != AssetRetirementStatus.Submitted)
            throw new InvalidOperationException("Only submitted retirements can be rejected.");

        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500)
            throw new ArgumentException("A rejection reason is required and cannot exceed 500 characters.");

        Status = AssetRetirementStatus.Rejected;
        RejectionReason = reason.Trim();
        RejectedAtUtc = DateTime.UtcNow;
    }

    public void Complete(Guid completedByUserId)
    {
        if (Status != AssetRetirementStatus.Approved)
            throw new InvalidOperationException("Only approved retirements can be completed.");

        if (completedByUserId == Guid.Empty)
            throw new ArgumentException("Completing user is required.");

        Status = AssetRetirementStatus.Completed;
        CompletedByUserId = completedByUserId;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != AssetRetirementStatus.Draft &&
            Status != AssetRetirementStatus.Rejected)
            throw new InvalidOperationException("Only draft or rejected retirements can be cancelled.");

        Status = AssetRetirementStatus.Cancelled;
    }
}
