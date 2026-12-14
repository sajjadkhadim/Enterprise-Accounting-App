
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
        ValidateCommon(
            residualValue,
            depreciableAmount,
            accumulatedDepreciation,
            usefulLifeMonths,
            monthsInPeriod);

        if (acquisitionCost <= 0)
            throw new ArgumentException(
                "Acquisition cost must be greater than zero.");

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
                amount = CalculateUnitsOfProduction(
                    depreciableAmount,
                    estimatedTotalUnits,
                    unitsProduced);
                break;

            default:
                throw new NotSupportedException(
                    $"Depreciation method '{method}' is not supported.");
        }

        return RoundAndCap(amount, depreciableAmount - accumulatedDepreciation);
    }

    public decimal CalculateProspective(
        DepreciationMethod method,
        decimal openingCarryingAmount,
        decimal residualValue,
        int remainingUsefulLifeMonths,
        int monthsInPeriod,
        decimal? estimatedTotalUnits = null,
        decimal? remainingEstimatedUnits = null,
        decimal? unitsProduced = null)
    {
        if (openingCarryingAmount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(openingCarryingAmount));

        if (residualValue < 0 ||
            residualValue >= openingCarryingAmount)
            throw new ArgumentOutOfRangeException(
                nameof(residualValue));

        if (remainingUsefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(remainingUsefulLifeMonths));

        if (monthsInPeriod <= 0 ||
            monthsInPeriod > remainingUsefulLifeMonths)
            throw new ArgumentOutOfRangeException(
                nameof(monthsInPeriod));

        var remainingDepreciableAmount =
            openingCarryingAmount - residualValue;

        decimal amount;

        switch (method)
        {
            case DepreciationMethod.StraightLine:
                if (unitsProduced.HasValue ||
                    estimatedTotalUnits.HasValue ||
                    remainingEstimatedUnits.HasValue)
                    throw new ArgumentException(
                        "Production units are not applicable to Straight Line depreciation.");

                amount =
                    remainingDepreciableAmount /
                    remainingUsefulLifeMonths * monthsInPeriod;
                break;

            case DepreciationMethod.DecliningBalance:
                if (unitsProduced.HasValue ||
                    estimatedTotalUnits.HasValue ||
                    remainingEstimatedUnits.HasValue)
                    throw new ArgumentException(
                        "Production units are not applicable to Declining Balance depreciation.");

                var periodRate =
                    (2m * monthsInPeriod) /
                    remainingUsefulLifeMonths;

                amount = Math.Min(
                    openingCarryingAmount * periodRate,
                    remainingDepreciableAmount);
                break;

            case DepreciationMethod.UnitsOfProduction:
                if (!remainingEstimatedUnits.HasValue ||
                    remainingEstimatedUnits.Value <= 0)
                    throw new InvalidOperationException(
                        "Remaining estimated production units must be configured.");

                if (!unitsProduced.HasValue ||
                    unitsProduced.Value <= 0)
                    throw new ArgumentException(
                        "Units produced must be greater than zero.");

                if (unitsProduced.Value > remainingEstimatedUnits.Value)
                    throw new ArgumentException(
                        "Units produced cannot exceed remaining estimated production units.");

                amount =
                    remainingDepreciableAmount /
                    remainingEstimatedUnits.Value *
                    unitsProduced.Value;
                break;

            default:
                throw new NotSupportedException(
                    $"Depreciation method '{method}' is not supported.");
        }

        return RoundAndCap(amount, remainingDepreciableAmount);
    }

    private static decimal CalculateUnitsOfProduction(
        decimal depreciableAmount,
        decimal? estimatedTotalUnits,
        decimal? unitsProduced)
    {
        if (!estimatedTotalUnits.HasValue ||
            estimatedTotalUnits.Value <= 0)
            throw new InvalidOperationException(
                "Estimated total production units must be configured.");

        if (!unitsProduced.HasValue ||
            unitsProduced.Value <= 0)
            throw new ArgumentException(
                "Units produced must be greater than zero.");

        if (unitsProduced.Value > estimatedTotalUnits.Value)
            throw new ArgumentException(
                "Units produced cannot exceed estimated total production units.");

        return depreciableAmount /
               estimatedTotalUnits.Value *
               unitsProduced.Value;
    }

    private static void ValidateCommon(
        decimal residualValue,
        decimal depreciableAmount,
        decimal accumulatedDepreciation,
        int usefulLifeMonths,
        int monthsInPeriod)
    {
        if (residualValue < 0)
            throw new ArgumentException(
                "Residual value cannot be negative.");

        if (depreciableAmount <= 0)
            throw new ArgumentException(
                "Depreciable amount must be greater than zero.");

        if (accumulatedDepreciation < 0 ||
            accumulatedDepreciation >= depreciableAmount)
            throw new ArgumentException(
                "Accumulated depreciation is outside the valid range.");

        if (usefulLifeMonths <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(usefulLifeMonths));

        if (monthsInPeriod <= 0 ||
            monthsInPeriod > usefulLifeMonths)
            throw new ArgumentOutOfRangeException(
                nameof(monthsInPeriod));
    }

    private static decimal RoundAndCap(
        decimal amount,
        decimal remainingAmount)
    {
        amount = decimal.Round(
            Math.Min(amount, remainingAmount),
            2,
            MidpointRounding.AwayFromZero);

        if (amount <= 0)
            throw new InvalidOperationException(
                "Calculated depreciation amount must be greater than zero.");

        return amount;
    }
}
