
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public class FixedAssetCipCost : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid CipProjectId { get; private set; }

    public string CostReference { get; private set; } = string.Empty;
    public string CostCategory { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public DateTime TransactionDateUtc { get; private set; }

    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";

    public string? VendorName { get; private set; }
    public string? SourceDocumentReference { get; private set; }

    public bool IsCapitalized { get; private set; }

    public Guid? CapitalizedFixedAssetId { get; private set; }
    public DateTime? CapitalizedAtUtc { get; private set; }

    private FixedAssetCipCost()
    {
    }

    public FixedAssetCipCost(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        string costReference,
        string costCategory,
        string description,
        DateTime transactionDateUtc,
        decimal amount,
        string currencyCode = "AED",
        string? vendorName = null,
        string? sourceDocumentReference = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (cipProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        if (string.IsNullOrWhiteSpace(costReference))
            throw new ArgumentException("Cost reference is required.");

        if (string.IsNullOrWhiteSpace(costCategory))
            throw new ArgumentException("Cost category is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        if (amount <= 0)
            throw new ArgumentException("Cost amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        CompanyId = companyId;
        CipProjectId = cipProjectId;
        CostReference = costReference.Trim();
        CostCategory = costCategory.Trim();
        Description = description.Trim();
        TransactionDateUtc = transactionDateUtc;
        Amount = amount;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        VendorName = vendorName?.Trim();
        SourceDocumentReference = sourceDocumentReference?.Trim();
    }

    public void MarkCapitalized(
        Guid fixedAssetId,
        DateTime capitalizedAtUtc)
    {
        if (IsCapitalized)
            throw new InvalidOperationException(
                "This CIP cost has already been capitalized.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        IsCapitalized = true;
        CapitalizedFixedAssetId = fixedAssetId;
        CapitalizedAtUtc = capitalizedAtUtc;
    }
}
