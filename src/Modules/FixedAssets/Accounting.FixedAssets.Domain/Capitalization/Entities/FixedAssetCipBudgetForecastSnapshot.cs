
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public class FixedAssetCipBudgetForecastSnapshot : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid CipProjectId { get; private set; }

    public DateTime ForecastedAtUtc { get; private set; }
    public DateTime ExpectedCompletionDateUtc { get; private set; }

    public decimal ApprovedBudget { get; private set; }
    public decimal ActualCostAtForecast { get; private set; }
    public decimal ForecastedTotalCost { get; private set; }

    public string CurrencyCode { get; private set; } = "AED";

    private FixedAssetCipBudgetForecastSnapshot()
    {
    }

    public FixedAssetCipBudgetForecastSnapshot(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        DateTime forecastedAtUtc,
        DateTime expectedCompletionDateUtc,
        decimal approvedBudget,
        decimal actualCostAtForecast,
        decimal forecastedTotalCost,
        string currencyCode)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (cipProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        if (approvedBudget <= 0)
            throw new ArgumentException("Approved budget must be positive.");

        if (actualCostAtForecast < 0)
            throw new ArgumentException("Actual cost cannot be negative.");

        if (forecastedTotalCost < 0)
            throw new ArgumentException("Forecasted cost cannot be negative.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        CompanyId = companyId;
        CipProjectId = cipProjectId;
        ForecastedAtUtc = forecastedAtUtc;
        ExpectedCompletionDateUtc = expectedCompletionDateUtc;
        ApprovedBudget = approvedBudget;
        ActualCostAtForecast = actualCostAtForecast;
        ForecastedTotalCost = forecastedTotalCost;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
    }
}
