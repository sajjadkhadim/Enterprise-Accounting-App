using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;

namespace Accounting.FixedAssets.Domain.PhysicalVerification.Entities;

public sealed class FixedAssetPhysicalVerification : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public string ReferenceNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public DateOnly VerificationDate { get; private set; }
    public DateOnly? CompletionDate { get; private set; }

    public PhysicalVerificationStatus Status { get; private set; }

    public Guid CreatedByUserId { get; private set; }
    public Guid? CompletedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    private FixedAssetPhysicalVerification()
    {
    }

    public FixedAssetPhysicalVerification(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string referenceNumber,
        string name,
        string? description,
        DateOnly verificationDate,
        Guid createdByUserId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Creator user ID is required.");

        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new ArgumentException("Reference number is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Verification name is required.");

        if (referenceNumber.Trim().Length > 50)
            throw new ArgumentException("Reference number cannot exceed 50 characters.");

        if (name.Trim().Length > 150)
            throw new ArgumentException("Name cannot exceed 150 characters.");

        if (description?.Length > 1000)
            throw new ArgumentException("Description cannot exceed 1000 characters.");

        if (verificationDate == default)
            throw new ArgumentException("Verification date is required.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        ReferenceNumber = referenceNumber.Trim().ToUpperInvariant();
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        VerificationDate = verificationDate;
        CreatedByUserId = createdByUserId;
        Status = PhysicalVerificationStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Start()
    {
        if (Status != PhysicalVerificationStatus.Draft)
            throw new InvalidOperationException(
                "Only draft verification campaigns can be started.");

        Status = PhysicalVerificationStatus.InProgress;
    }

    public void SubmitForReview()
    {
        if (Status != PhysicalVerificationStatus.InProgress)
            throw new InvalidOperationException(
                "Only in-progress campaigns can be submitted for review.");

        Status = PhysicalVerificationStatus.PendingReview;
    }

    public void Complete(Guid completedByUserId, DateOnly completionDate)
    {
        if (Status != PhysicalVerificationStatus.PendingReview)
            throw new InvalidOperationException(
                "Only campaigns pending review can be completed.");

        if (completedByUserId == Guid.Empty)
            throw new ArgumentException("Completing user ID is required.");

        if (completionDate < VerificationDate)
            throw new ArgumentException(
                "Completion date cannot precede the verification date.");

        CompletedByUserId = completedByUserId;
        CompletionDate = completionDate;
        CompletedAtUtc = DateTime.UtcNow;
        Status = PhysicalVerificationStatus.Completed;
    }

    public void Cancel()
    {
        if (Status == PhysicalVerificationStatus.Completed ||
            Status == PhysicalVerificationStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "Completed or cancelled campaigns cannot be cancelled.");
        }

        Status = PhysicalVerificationStatus.Cancelled;
    }

    public void UpdateDetails(
        string name,
        string? description,
        DateOnly verificationDate)
    {
        if (Status != PhysicalVerificationStatus.Draft)
            throw new InvalidOperationException(
                "Only draft campaigns can be updated.");

        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
            throw new ArgumentException("A valid name is required (maximum 150 characters).");

        if (description?.Length > 1000)
            throw new ArgumentException("Description cannot exceed 1000 characters.");

        if (verificationDate == default)
            throw new ArgumentException("Verification date is required.");

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        VerificationDate = verificationDate;
    }
}