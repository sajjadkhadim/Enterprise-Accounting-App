
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Depreciation.Enums;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class FixedAssetDepreciationCalculator
{
    public decimal Calculate(
        DepreciationMethod method,
        decimal acquisitionCost,
        decimal residualValue,
        decimal depreciableAmount,
        decimal accumulatedDepreciation,
        int usefulLifeMonths,
        int monthsInPeriod,
        decimal? estimatedTotalUnits = null,
        decimal? unitsProduced = null)
    {
        if (acquisitionCost <= 0)
            throw new ArgumentException(
                "Acquisition cost must be greater than zero.");

        if (residualValue < 0 || residualValue >= acquisitionCost)
            throw new ArgumentException(
                "Residual value must be nonnegative and less than acquisition cost.");

        if (depreciableAmount <= 0)
            throw new ArgumentException(
                "Depreciable amount must be greater than zero.");

        if (accumulatedDepreciation < 0)
            throw new ArgumentException(
                "Accumulated depreciation cannot be negative.");

        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(usefulLifeMonths));

        if (monthsInPeriod <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(monthsInPeriod));

        decimal amount;

        switch (method)
        {
            case DepreciationMethod.StraightLine:
                if (unitsProduced.HasValue)
                    throw new ArgumentException(
                        "Units produced can only be supplied for Units of Production depreciation.");

                amount =
                    ((acquisitionCost - residualValue) /
                     usefulLifeMonths) * monthsInPeriod;
                break;

            case DepreciationMethod.DecliningBalance:
                if (unitsProduced.HasValue)
                    throw new ArgumentException(
                        "Units produced can only be supplied for Units of Production depreciation.");

                var openingNetBookValue =
                    acquisitionCost - accumulatedDepreciation;

                var periodRate =
                    (2m * monthsInPeriod) / usefulLifeMonths;

                amount = Math.Min(
                    openingNetBookValue * periodRate,
                    openingNetBookValue - residualValue);
                break;

            case DepreciationMethod.UnitsOfProduction:
                if (!estimatedTotalUnits.HasValue ||
                    estimatedTotalUnits.Value <= 0)
                {
                    throw new InvalidOperationException(
                        "Estimated total production units must be configured.");
                }

                if (!unitsProduced.HasValue ||
                    unitsProduced.Value <= 0)
                {
                    throw new ArgumentException(
                        "Units produced must be greater than zero.");
                }

                if (unitsProduced.Value > estimatedTotalUnits.Value)
                    throw new ArgumentException(
                        "Units produced cannot exceed estimated total production units.");

                amount =
                    (depreciableAmount / estimatedTotalUnits.Value) *
                    unitsProduced.Value;
                break;

            default:
                throw new NotSupportedException(
                    $"Depreciation method '{method}' is not supported.");
        }

        var remainingDepreciableAmount =
            depreciableAmount - accumulatedDepreciation;

        amount = decimal.Round(
            Math.Min(amount, remainingDepreciableAmount),
            2,
            MidpointRounding.AwayFromZero);

        if (amount <= 0)
            throw new InvalidOperationException(
                "Calculated depreciation amount must be greater than zero.");

        return amount;
    }
}
