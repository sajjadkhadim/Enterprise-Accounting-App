
using Accounting.Domain.Common;
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public sealed class FixedAssetCipPeriodClose : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FiscalPeriodId { get; private set; }

    public DateTime ClosedAtUtc { get; private set; }
    public Guid ClosedByUserId { get; private set; }

    public int TotalProjects { get; private set; }
    public int ReconciledProjects { get; private set; }
    public decimal TotalAccumulatedCost { get; private set; }

    public string CurrencyCode { get; private set; } = "AED";

    public string Status { get; private set; } = "Closed";

    public string? ClosingComments { get; private set; }

    private FixedAssetCipPeriodClose()
    {
    }

    public FixedAssetCipPeriodClose(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        Guid closedByUserId,
        int totalProjects,
        int reconciledProjects,
        decimal totalAccumulatedCost,
        string currencyCode,
        string? closingComments = null)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fiscalPeriodId == Guid.Empty ||
            closedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, fiscal period, and closing user IDs are required.");
        }

        if (totalProjects < 0 ||
            reconciledProjects < 0 ||
            reconciledProjects > totalProjects)
        {
            throw new ArgumentException(
                "Invalid project reconciliation totals.");
        }

        if (totalAccumulatedCost < 0)
            throw new ArgumentOutOfRangeException(
                nameof(totalAccumulatedCost));

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A valid three-character currency code is required.");
        }

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FiscalPeriodId = fiscalPeriodId;
        ClosedByUserId = closedByUserId;
        ClosedAtUtc = DateTime.UtcNow;
        TotalProjects = totalProjects;
        ReconciledProjects = reconciledProjects;
        TotalAccumulatedCost = totalAccumulatedCost;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        ClosingComments = string.IsNullOrWhiteSpace(closingComments)
            ? null
            : closingComments.Trim();
    }

    public void Reopen()
    {
        if (Status != "Closed")
        {
            throw new InvalidOperationException(
                "Only closed CIP periods can be reopened.");
        }

        Status = "Reopened";
    }

    public void Reclose(
    Guid closedByUserId,
    int totalProjects,
    int reconciledProjects,
    decimal totalAccumulatedCost,
    string currencyCode,
    string? closingComments = null)
    {
        if (Status != "Reopened")
            throw new InvalidOperationException(
                "Only reopened CIP periods can be closed again.");

        if (closedByUserId == Guid.Empty)
            throw new ArgumentException("Closing user is required.");

        if (totalProjects < 0 ||
            reconciledProjects < 0 ||
            reconciledProjects > totalProjects)
            throw new ArgumentException("Invalid project reconciliation totals.");

        if (totalAccumulatedCost < 0)
            throw new ArgumentOutOfRangeException(nameof(totalAccumulatedCost));

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        ClosedAtUtc = DateTime.UtcNow;
        ClosedByUserId = closedByUserId;
        TotalProjects = totalProjects;
        ReconciledProjects = reconciledProjects;
        TotalAccumulatedCost = totalAccumulatedCost;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        ClosingComments = string.IsNullOrWhiteSpace(closingComments)
            ? null
            : closingComments.Trim();

        Status = "Closed";
    }
}
