using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Domain.Leases.Entities;

public sealed class FixedAssetLease : TenantEntity
{
    private FixedAssetLease()
    {
    }

    public FixedAssetLease(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        string leaseNumber,
        string description,
        string lessorName,
        LeaseClassification classification,
        DateOnly commencementDate,
        DateOnly startDate,
        DateOnly endDate,
        string currencyCode,
        LeasePaymentFrequency paymentFrequency,
        LeasePaymentTiming paymentTiming,
        decimal periodicPayment,
        decimal discountRate,
        LeaseDiscountRateType discountRateType,
        int paymentCount,
        decimal initialDirectCosts = 0m,
        decimal leaseIncentives = 0m,
        decimal initialRestorationCost = 0m,
        bool hasPurchaseOption = false,
        decimal purchaseOptionAmount = 0m,
        bool reasonablyCertainToExercisePurchaseOption = false,
        bool hasTerminationOption = false,
        DateOnly? terminationOptionDate = null,
        bool reasonablyCertainNotToTerminate = false,
        bool isShortTermExemptionApplied = false,
        bool isLowValueExemptionApplied = false)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.", nameof(accountingBookId));

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Right-of-use asset reference is required.", nameof(fixedAssetId));

        if (string.IsNullOrWhiteSpace(leaseNumber))
            throw new ArgumentException("Lease number is required.", nameof(leaseNumber));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Lease description is required.", nameof(description));

        if (string.IsNullOrWhiteSpace(lessorName))
            throw new ArgumentException("Lessor name is required.", nameof(lessorName));

        if (!Enum.IsDefined(classification))
            throw new ArgumentOutOfRangeException(nameof(classification));

        if (commencementDate == default || startDate == default || endDate == default)
            throw new ArgumentException("Lease dates are required.");

        if (startDate < commencementDate)
            throw new ArgumentException("Lease start date cannot precede commencement date.");

        if (endDate < startDate)
            throw new ArgumentException("Lease end date cannot precede start date.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A three-character currency code is required.", nameof(currencyCode));

        if (!Enum.IsDefined(paymentFrequency))
            throw new ArgumentOutOfRangeException(nameof(paymentFrequency));

        if (!Enum.IsDefined(paymentTiming))
            throw new ArgumentOutOfRangeException(nameof(paymentTiming));

        if (!Enum.IsDefined(discountRateType))
            throw new ArgumentOutOfRangeException(nameof(discountRateType));

        if (periodicPayment < 0)
            throw new ArgumentOutOfRangeException(nameof(periodicPayment));

        if (discountRate < 0 || discountRate >= 1)
            throw new ArgumentOutOfRangeException(nameof(discountRate));

        if (paymentCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(paymentCount));

        if (initialDirectCosts < 0 || leaseIncentives < 0 || initialRestorationCost < 0)
            throw new ArgumentException("Initial costs, incentives, and restoration costs cannot be negative.");

        if (purchaseOptionAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(purchaseOptionAmount));

        if (reasonablyCertainToExercisePurchaseOption && !hasPurchaseOption)
            throw new ArgumentException("A purchase option must exist before it can be reasonably certain to be exercised.");

        if (hasTerminationOption && terminationOptionDate.HasValue &&
            (terminationOptionDate.Value < startDate || terminationOptionDate.Value > endDate))
            throw new ArgumentException("Termination option date must fall within the lease term.");

        if (isShortTermExemptionApplied && classification != LeaseClassification.ShortTermLease)
            throw new ArgumentException("Short-term exemption requires short-term lease classification.");

        if (isLowValueExemptionApplied && classification != LeaseClassification.LowValueAssetLease)
            throw new ArgumentException("Low-value exemption requires low-value lease classification.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        LeaseNumber = leaseNumber.Trim();
        Description = description.Trim();
        LessorName = lessorName.Trim();
        Classification = classification;
        CommencementDate = commencementDate;
        StartDate = startDate;
        EndDate = endDate;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        PaymentFrequency = paymentFrequency;
        PaymentTiming = paymentTiming;
        PeriodicPayment = decimal.Round(periodicPayment, 2, MidpointRounding.AwayFromZero);
        DiscountRate = discountRate;
        DiscountRateType = discountRateType;
        PaymentCount = paymentCount;
        InitialDirectCosts = decimal.Round(initialDirectCosts, 2, MidpointRounding.AwayFromZero);
        LeaseIncentives = decimal.Round(leaseIncentives, 2, MidpointRounding.AwayFromZero);
        InitialRestorationCost = decimal.Round(initialRestorationCost, 2, MidpointRounding.AwayFromZero);
        HasPurchaseOption = hasPurchaseOption;
        PurchaseOptionAmount = decimal.Round(purchaseOptionAmount, 2, MidpointRounding.AwayFromZero);
        ReasonablyCertainToExercisePurchaseOption = reasonablyCertainToExercisePurchaseOption;
        HasTerminationOption = hasTerminationOption;
        TerminationOptionDate = terminationOptionDate;
        ReasonablyCertainNotToTerminate = reasonablyCertainNotToTerminate;
        IsShortTermExemptionApplied = isShortTermExemptionApplied;
        IsLowValueExemptionApplied = isLowValueExemptionApplied;

        Status = LeaseStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public string LeaseNumber { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string LessorName { get; private set; } = string.Empty;

    public LeaseClassification Classification { get; private set; }
    public LeaseStatus Status { get; private set; }

    public DateOnly CommencementDate { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public LeasePaymentFrequency PaymentFrequency { get; private set; }
    public LeasePaymentTiming PaymentTiming { get; private set; }

    public decimal PeriodicPayment { get; private set; }
    public decimal DiscountRate { get; private set; }
    public LeaseDiscountRateType DiscountRateType { get; private set; }
    public int PaymentCount { get; private set; }

    public decimal InitialDirectCosts { get; private set; }
    public decimal LeaseIncentives { get; private set; }
    public decimal InitialRestorationCost { get; private set; }

    public bool HasPurchaseOption { get; private set; }
    public decimal PurchaseOptionAmount { get; private set; }
    public bool ReasonablyCertainToExercisePurchaseOption { get; private set; }

    public bool HasTerminationOption { get; private set; }
    public DateOnly? TerminationOptionDate { get; private set; }
    public bool ReasonablyCertainNotToTerminate { get; private set; }

    public bool IsShortTermExemptionApplied { get; private set; }
    public bool IsLowValueExemptionApplied { get; private set; }

    public decimal InitialLeaseLiability { get; private set; }
    public decimal InitialRightOfUseAsset { get; private set; }

    public Guid? LeaseLiabilityAccountId { get; private set; }
    public Guid? RightOfUseAssetAccountId { get; private set; }
    public Guid? DepreciationExpenseAccountId { get; private set; }
    public Guid? InterestExpenseAccountId { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public Guid? CreatedByUserId { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public DateTime? ActivatedAtUtc { get; private set; }
    public DateTime? TerminatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public DateTime? CreatedAt { get; private set; }

    public string? TerminationReason { get; private set; }

    public void SetInitialMeasurement(
        decimal initialLeaseLiability,
        decimal initialRightOfUseAsset)
    {
        EnsureStatus(LeaseStatus.Draft);

        if (initialLeaseLiability < 0 || initialRightOfUseAsset < 0)
            throw new ArgumentOutOfRangeException(nameof(initialLeaseLiability));

        InitialLeaseLiability = decimal.Round(
            initialLeaseLiability, 2, MidpointRounding.AwayFromZero);

        InitialRightOfUseAsset = decimal.Round(
            initialRightOfUseAsset, 2, MidpointRounding.AwayFromZero);
    }

    public void ConfigureAccounts(
        Guid leaseLiabilityAccountId,
        Guid rightOfUseAssetAccountId,
        Guid depreciationExpenseAccountId,
        Guid interestExpenseAccountId)
    {
        EnsureStatus(LeaseStatus.Draft);

        var accounts = new[]
        {
            leaseLiabilityAccountId,
            rightOfUseAssetAccountId,
            depreciationExpenseAccountId,
            interestExpenseAccountId
        };

        if (accounts.Any(x => x == Guid.Empty))
            throw new ArgumentException("All lease accounts are required.");

        if (accounts.Distinct().Count() != accounts.Length)
            throw new ArgumentException("Lease accounts must be different.");

        LeaseLiabilityAccountId = leaseLiabilityAccountId;
        RightOfUseAssetAccountId = rightOfUseAssetAccountId;
        DepreciationExpenseAccountId = depreciationExpenseAccountId;
        InterestExpenseAccountId = interestExpenseAccountId;
    }

    public void SetCreatedBy(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User is required.", nameof(userId));

        CreatedByUserId = userId;
    }

    public void Submit()
    {
        EnsureStatus(LeaseStatus.Draft);

        if (InitialLeaseLiability <= 0 || InitialRightOfUseAsset <= 0)
            throw new InvalidOperationException("Initial lease measurement must be completed.");

        if (!LeaseLiabilityAccountId.HasValue ||
            !RightOfUseAssetAccountId.HasValue ||
            !DepreciationExpenseAccountId.HasValue ||
            !InterestExpenseAccountId.HasValue)
            throw new InvalidOperationException("Lease accounts must be configured.");

        Status = LeaseStatus.PendingApproval;
        SubmittedAtUtc = DateTime.UtcNow;
    }

    public void Approve(Guid approvedByUserId)
    {
        EnsureStatus(LeaseStatus.PendingApproval);

        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException("Approver is required.", nameof(approvedByUserId));

        ApprovedByUserId = approvedByUserId;
        ApprovedAtUtc = DateTime.UtcNow;
        Status = LeaseStatus.Approved;
    }

    public void Activate(Guid journalEntryId)
    {
        EnsureStatus(LeaseStatus.Approved);

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry is required.", nameof(journalEntryId));

        JournalEntryId = journalEntryId;
        ActivatedAtUtc = DateTime.UtcNow;
        Status = LeaseStatus.Active;
    }

    public void Terminate(
        LeaseTerminationReason reason,
        string? notes = null)
    {
        if (Status != LeaseStatus.Active && Status != LeaseStatus.Modified)
            throw new InvalidOperationException("Only active leases can be terminated.");

        if (!Enum.IsDefined(reason))
            throw new ArgumentOutOfRangeException(nameof(reason));

        TerminationReason = string.IsNullOrWhiteSpace(notes)
            ? reason.ToString()
            : $"{reason}: {notes.Trim()}";

        TerminatedAtUtc = DateTime.UtcNow;
        Status = LeaseStatus.Terminated;
    }

    public void Complete()
    {
        if (Status != LeaseStatus.Active && Status != LeaseStatus.Modified)
            throw new InvalidOperationException("Only active leases can be completed.");

        CompletedAtUtc = DateTime.UtcNow;
        Status = LeaseStatus.Completed;
    }

    public void Cancel(string reason)
    {
        if (Status != LeaseStatus.Draft && Status != LeaseStatus.PendingApproval)
            throw new InvalidOperationException("Only draft or pending leases can be cancelled.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason is required.", nameof(reason));

        TerminationReason = reason.Trim();
        Status = LeaseStatus.Cancelled;
    }

    private void EnsureStatus(LeaseStatus expected)
    {
        if (Status != expected)
            throw new InvalidOperationException(
                $"Lease must be in {expected} status. Current status: {Status}.");
    }
}