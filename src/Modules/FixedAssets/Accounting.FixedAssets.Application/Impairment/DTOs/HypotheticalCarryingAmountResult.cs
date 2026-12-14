
namespace Accounting.FixedAssets.Application.Impairment.DTOs;

public sealed record HypotheticalCarryingAmountResult(
    Guid FixedAssetId,
    DateOnly AssessmentDate,
    decimal HypotheticalCarryingAmount,
    decimal AccumulatedHypotheticalDepreciation,
    decimal AccumulatedHypotheticalRevaluationAdjustment,
    string MeasurementModel,
    bool HistoricalDataComplete);
