namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record ReviseAssetRevaluationRequest(
    string Reason,
    decimal NewCarryingValue,
    string? ValuationMethod = null,
    string? ValuationReference = null);