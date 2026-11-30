using Accounting.Domain.Common.Entities;
using Accounting.CashManagement.Domain.Forecasting.Enums;

namespace Accounting.CashManagement.Domain.Forecasting.Entities;

public sealed class ForecastAdjustment : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid? BankAccountId { get; private set; }

    public string Reference { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public ForecastAdjustmentType AdjustmentType { get; private set; }
    public ForecastAdjustmentStatus Status { get; private set; }

    public DateOnly ExpectedDate { get; private set; }
    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public Guid CreatedByUserId { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    private ForecastAdjustment()
    {
    }

    public ForecastAdjustment(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId,
        string reference,
        string description,
        ForecastAdjustmentType adjustmentType,
        DateOnly expectedDate,
        decimal amount,
        string currencyCode,
        Guid createdByUserId)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID cannot be empty.");

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Created by user ID is required.");

        if (string.IsNullOrWhiteSpace(reference))
            throw new ArgumentException("Reference is required.");

        if (reference.Trim().Length > 100)
            throw new ArgumentException("Reference cannot exceed 100 characters.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        if (description.Trim().Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (!Enum.IsDefined(adjustmentType))
            throw new ArgumentException("Invalid adjustment type.");

        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (decimal.Round(amount, 2) != amount)
            throw new ArgumentException("Amount cannot exceed two decimal places.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain three characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankAccountId = bankAccountId;

        Reference = reference.Trim();
        Description = description.Trim();

        AdjustmentType = adjustmentType;
        Status = ForecastAdjustmentStatus.Draft;

        ExpectedDate = expectedDate;
        Amount = amount;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();

        CreatedByUserId = createdByUserId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        Guid? bankAccountId,
        string reference,
        string description,
        ForecastAdjustmentType adjustmentType,
        DateOnly expectedDate,
        decimal amount,
        string currencyCode)
    {
        if (Status != ForecastAdjustmentStatus.Draft)
            throw new InvalidOperationException(
                "Only draft forecast adjustments can be updated.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException(
                "Bank account ID cannot be empty.",
                nameof(bankAccountId));

        if (string.IsNullOrWhiteSpace(reference) || reference.Length > 100)
            throw new ArgumentException(
                "Reference is required and cannot exceed 100 characters.",
                nameof(reference));

        if (string.IsNullOrWhiteSpace(description) || description.Length > 500)
            throw new ArgumentException(
                "Description is required and cannot exceed 500 characters.",
                nameof(description));

        if (!Enum.IsDefined(adjustmentType))
            throw new ArgumentOutOfRangeException(nameof(adjustmentType));

        if (amount <= 0 || decimal.Round(amount, 2) != amount)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Amount must be positive and have no more than two decimal places.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Length != 3 ||
            currencyCode != currencyCode.ToUpperInvariant())
            throw new ArgumentException(
                "Currency code must be three uppercase characters.",
                nameof(currencyCode));

        BankAccountId = bankAccountId;
        Reference = reference.Trim();
        Description = description.Trim();
        AdjustmentType = adjustmentType;
        ExpectedDate = expectedDate;
        Amount = amount;
        CurrencyCode = currencyCode;
    }

    public void SubmitForApproval()
    {
        if (Status != ForecastAdjustmentStatus.Draft)
            throw new InvalidOperationException(
                "Only draft forecast adjustments can be submitted.");

        Status = ForecastAdjustmentStatus.PendingApproval;
    }

    public void Approve(Guid approvedByUserId)
    {
        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException("Approver user ID is required.");

        if (Status != ForecastAdjustmentStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending forecast adjustments can be approved.");

        if (approvedByUserId == CreatedByUserId)
            throw new InvalidOperationException(
                "The creator cannot approve their own forecast adjustment.");

        ApprovedByUserId = approvedByUserId;
        ApprovedAtUtc = DateTime.UtcNow;
        Status = ForecastAdjustmentStatus.Approved;
    }

    public void Reject()
    {
        if (Status != ForecastAdjustmentStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending forecast adjustments can be rejected.");

        Status = ForecastAdjustmentStatus.Rejected;
    }

    public void Cancel()
    {
        if (Status == ForecastAdjustmentStatus.Cancelled)
            throw new InvalidOperationException(
                "Forecast adjustment is already cancelled.");

        if (Status == ForecastAdjustmentStatus.Approved)
            throw new InvalidOperationException(
                "Approved adjustments cannot be cancelled.");

        Status = ForecastAdjustmentStatus.Cancelled;
    }
}