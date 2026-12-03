using Accounting.FixedAssets.Domain.Revaluations.Enums;

namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record CreateAssetRevaluationRequest(
    Guid FixedAssetId,
    string ReferenceNumber,
    string Reason,
    AssetRevaluationType RevaluationType,
    DateOnly RevaluationDate,
    decimal NewCarryingValue,
    string? ValuationMethod = null,
    string? ValuationReference = null);