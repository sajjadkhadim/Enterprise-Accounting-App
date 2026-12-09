
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsuranceClaim : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public Guid InsurancePolicyId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public string ClaimNumber { get; private set; } = string.Empty;
    public DateOnly IncidentDate { get; private set; }
    public DateOnly ClaimDate { get; private set; }

    public string IncidentDescription { get; private set; } = string.Empty;

    public decimal ClaimedAmount { get; private set; }
    public decimal? ApprovedAmount { get; private set; }
    public decimal? SettledAmount { get; private set; }

    public InsuranceClaimStatus Status { get; private set; }

    public string? InsurerReference { get; private set; }
    public string? ResolutionNotes { get; private set; }
    public Guid? ApprovalJournalEntryId { get; private set; }
    public Guid? SettlementJournalEntryId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }
    public DateTime? SettledAtUtc { get; private set; }

    private FixedAssetInsuranceClaim()
    {
    }

    public FixedAssetInsuranceClaim(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid insurancePolicyId,
        Guid fixedAssetId,
        string claimNumber,
        DateOnly incidentDate,
        DateOnly claimDate,
        string incidentDescription,
        decimal claimedAmount)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            insurancePolicyId == Guid.Empty ||
            fixedAssetId == Guid.Empty)
            throw new ArgumentException("Company, book, policy and asset IDs are required.");

        if (string.IsNullOrWhiteSpace(claimNumber))
            throw new ArgumentException("Claim number is required.");

        if (claimNumber.Trim().Length > 50)
            throw new ArgumentException("Claim number cannot exceed 50 characters.");

        if (incidentDate == default || claimDate < incidentDate)
            throw new ArgumentException("Invalid incident or claim date.");

        if (string.IsNullOrWhiteSpace(incidentDescription))
            throw new ArgumentException("Incident description is required.");

        if (incidentDescription.Trim().Length > 2000)
            throw new ArgumentException("Incident description cannot exceed 2000 characters.");

        if (claimedAmount <= 0)
            throw new ArgumentException("Claimed amount must be greater than zero.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InsurancePolicyId = insurancePolicyId;
        FixedAssetId = fixedAssetId;
        ClaimNumber = claimNumber.Trim().ToUpperInvariant();
        IncidentDate = incidentDate;
        ClaimDate = claimDate;
        IncidentDescription = incidentDescription.Trim();
        ClaimedAmount = decimal.Round(claimedAmount, 2);

        Status = InsuranceClaimStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Submit(string? insurerReference = null)
    {
        if (Status != InsuranceClaimStatus.Draft)
            throw new InvalidOperationException("Only draft claims can be submitted.");

        Status = InsuranceClaimStatus.Submitted;
        InsurerReference = NormalizeOptional(insurerReference, 100);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void StartReview()
    {
        if (Status != InsuranceClaimStatus.Submitted)
            throw new InvalidOperationException("Only submitted claims can enter review.");

        Status = InsuranceClaimStatus.UnderReview;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Approve(decimal approvedAmount, string? notes = null)
    {
        if (Status != InsuranceClaimStatus.UnderReview)
            throw new InvalidOperationException("Only claims under review can be approved.");

        if (approvedAmount <= 0 || approvedAmount > ClaimedAmount)
            throw new ArgumentException("Approved amount must be greater than zero and cannot exceed the claimed amount.");

        ApprovedAmount = decimal.Round(approvedAmount, 2);
        ResolutionNotes = NormalizeOptional(notes, 2000);

        Status = ApprovedAmount == ClaimedAmount
            ? InsuranceClaimStatus.Approved
            : InsuranceClaimStatus.PartiallyApproved;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (Status != InsuranceClaimStatus.UnderReview)
            throw new InvalidOperationException("Only claims under review can be rejected.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("A rejection reason is required.");

        ResolutionNotes = NormalizeOptional(reason, 2000);
        Status = InsuranceClaimStatus.Rejected;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Settle(decimal settledAmount, string? notes = null)
    {
        if (Status != InsuranceClaimStatus.Approved &&
            Status != InsuranceClaimStatus.PartiallyApproved)
            throw new InvalidOperationException("Only approved claims can be settled.");

        if (settledAmount <= 0 ||
            settledAmount > ApprovedAmount!.Value)
            throw new ArgumentException("Settled amount must be greater than zero and cannot exceed the approved amount.");

        SettledAmount = decimal.Round(settledAmount, 2);
        ResolutionNotes = NormalizeOptional(notes, 2000);
        Status = InsuranceClaimStatus.Settled;
        SettledAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Withdraw(string? reason = null)
    {
        if (Status == InsuranceClaimStatus.Settled ||
            Status == InsuranceClaimStatus.Rejected ||
            Status == InsuranceClaimStatus.Withdrawn)
            throw new InvalidOperationException("This claim cannot be withdrawn.");

        ResolutionNotes = NormalizeOptional(reason, 2000);
        Status = InsuranceClaimStatus.Withdrawn;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void AssociateApprovalJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (ApprovalJournalEntryId.HasValue)
            throw new InvalidOperationException(
                "An approval journal entry is already associated with this claim.");

        ApprovalJournalEntryId = journalEntryId;
    }

    public void AssociateSettlementJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (SettlementJournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A settlement journal entry is already associated with this claim.");

        SettlementJournalEntryId = journalEntryId;
    }

    private static string? NormalizeOptional(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.Length > maxLength)
            throw new ArgumentException($"Value cannot exceed {maxLength} characters.");

        return value;
    }
}
