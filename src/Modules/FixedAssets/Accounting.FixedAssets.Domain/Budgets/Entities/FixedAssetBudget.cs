
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Budgets.Enums;

namespace Accounting.FixedAssets.Domain.Budgets.Entities;

public sealed class FixedAssetBudget : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public string BudgetCode { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public int FiscalYear { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public decimal TotalBudgetAmount { get; private set; }

    public FixedAssetBudgetStatus Status { get; private set; }

    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Guid? ApprovedByUserId { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    public DateTime? ClosedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }

    private FixedAssetBudget() { }

    public FixedAssetBudget(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string budgetCode,
        string name,
        string? description,
        int fiscalYear,
        DateOnly startDate,
        DateOnly endDate,
        string currencyCode,
        decimal totalBudgetAmount,
        Guid createdByUserId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Created by user ID is required.");

        BudgetCode = Normalize(budgetCode, 30, "Budget code");
        Name = Normalize(name, 150, "Budget name");

        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        if (Description?.Length > 1000)
            throw new ArgumentException(
                "Description cannot exceed 1000 characters.");

        if (fiscalYear < 2000 || fiscalYear > 9999)
            throw new ArgumentException("Invalid fiscal year.");

        if (startDate > endDate)
            throw new ArgumentException(
                "Start date cannot be later than end date.");

        if (startDate.Year != fiscalYear || endDate.Year != fiscalYear)
            throw new ArgumentException(
                "Budget dates must belong to the selected fiscal year.");

        currencyCode = currencyCode?.Trim().ToUpperInvariant() ?? string.Empty;

        if (currencyCode.Length != 3 ||
            currencyCode.Any(c => !char.IsAsciiLetterUpper(c)))
        {
            throw new ArgumentException(
                "Currency code must contain three uppercase letters.");
        }

        if (totalBudgetAmount <= 0)
            throw new ArgumentException(
                "Total budget amount must be greater than zero.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FiscalYear = fiscalYear;
        StartDate = startDate;
        EndDate = endDate;
        CurrencyCode = currencyCode;
        TotalBudgetAmount = decimal.Round(
            totalBudgetAmount, 2, MidpointRounding.AwayFromZero);
        CreatedByUserId = createdByUserId;
        CreatedAtUtc = DateTime.UtcNow;
        Status = FixedAssetBudgetStatus.Draft;
    }

    public void UpdateDetails(
        string name,
        string? description,
        decimal totalBudgetAmount)
    {
        EnsureDraft();

        Name = Normalize(name, 150, "Budget name");

        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        if (Description?.Length > 1000)
            throw new ArgumentException(
                "Description cannot exceed 1000 characters.");

        if (totalBudgetAmount <= 0)
            throw new ArgumentException(
                "Total budget amount must be greater than zero.");

        TotalBudgetAmount = decimal.Round(
            totalBudgetAmount, 2, MidpointRounding.AwayFromZero);
    }

    public void SubmitForApproval()
    {
        EnsureDraft();
        Status = FixedAssetBudgetStatus.PendingApproval;
    }

    public void Approve(Guid approvedByUserId)
    {
        if (Status != FixedAssetBudgetStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending budgets can be approved.");

        if (approvedByUserId == Guid.Empty)
            throw new ArgumentException("Approver user ID is required.");

        if (approvedByUserId == CreatedByUserId)
            throw new InvalidOperationException(
                "The budget creator cannot approve their own budget.");

        ApprovedByUserId = approvedByUserId;
        ApprovedAtUtc = DateTime.UtcNow;
        Status = FixedAssetBudgetStatus.Approved;
    }

    public void Reject()
    {
        if (Status != FixedAssetBudgetStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending budgets can be rejected.");

        Status = FixedAssetBudgetStatus.Rejected;
    }

    public void Revise()
    {
        if (Status != FixedAssetBudgetStatus.Rejected)
            throw new InvalidOperationException(
                "Only rejected budgets can be revised.");

        Status = FixedAssetBudgetStatus.Draft;
        ApprovedByUserId = null;
        ApprovedAtUtc = null;
    }

    public void Close()
    {
        if (Status != FixedAssetBudgetStatus.Approved)
            throw new InvalidOperationException(
                "Only approved budgets can be closed.");

        Status = FixedAssetBudgetStatus.Closed;
        ClosedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != FixedAssetBudgetStatus.Draft &&
            Status != FixedAssetBudgetStatus.Rejected &&
            Status != FixedAssetBudgetStatus.Approved)
        {
            throw new InvalidOperationException(
                "This budget cannot be cancelled in its current status.");
        }

        Status = FixedAssetBudgetStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
    }

    private void EnsureDraft()
    {
        if (Status != FixedAssetBudgetStatus.Draft)
            throw new InvalidOperationException(
                "Only draft budgets can be modified.");
    }

    public void RecalculateTotalBudgetAmount(
    decimal totalBudgetAmount)
    {
        EnsureDraft();

        if (totalBudgetAmount <= 0)
            throw new ArgumentException(
                "Total budget amount must be greater than zero.");

        TotalBudgetAmount = decimal.Round(
            totalBudgetAmount,
            2,
            MidpointRounding.AwayFromZero);
    }

    private static string Normalize(
        string value,
        int maxLength,
        string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} is required.");

        value = value.Trim();

        if (value.Length > maxLength)
            throw new ArgumentException(
                $"{fieldName} cannot exceed {maxLength} characters.");

        return value;
    }
}
