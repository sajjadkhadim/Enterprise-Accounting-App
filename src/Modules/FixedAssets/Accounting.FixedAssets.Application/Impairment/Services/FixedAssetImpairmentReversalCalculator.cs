
namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class FixedAssetImpairmentReversalCalculator
{
    public decimal CalculateMaximumPermittedReversal(
        decimal outstandingRecognizedImpairment,
        decimal hypotheticalCarryingAmountWithoutImpairment,
        decimal currentCarryingAmount)
    {
        if (outstandingRecognizedImpairment < 0)
            throw new ArgumentOutOfRangeException(
                nameof(outstandingRecognizedImpairment));

        if (hypotheticalCarryingAmountWithoutImpairment < 0)
            throw new ArgumentOutOfRangeException(
                nameof(hypotheticalCarryingAmountWithoutImpairment));

        if (currentCarryingAmount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(currentCarryingAmount));

        var availableHeadroom = Math.Max(
            0m,
            hypotheticalCarryingAmountWithoutImpairment
            - currentCarryingAmount);

        var maximumReversal = Math.Min(
            outstandingRecognizedImpairment,
            availableHeadroom);

        return decimal.Round(
            maximumReversal,
            2,
            MidpointRounding.AwayFromZero);
    }

    public decimal CalculatePermittedReversal(
        decimal recoverableAmount,
        decimal outstandingRecognizedImpairment,
        decimal hypotheticalCarryingAmountWithoutImpairment,
        decimal currentCarryingAmount)
    {
        if (recoverableAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(recoverableAmount));

        var maximumReversal = CalculateMaximumPermittedReversal(
            outstandingRecognizedImpairment,
            hypotheticalCarryingAmountWithoutImpairment,
            currentCarryingAmount);

        var recoverableAmountIncrease = Math.Max(
            0m,
            recoverableAmount - currentCarryingAmount);

        return decimal.Round(
            Math.Min(maximumReversal, recoverableAmountIncrease),
            2,
            MidpointRounding.AwayFromZero);
    }
}
