namespace Accounting.FixedAssets.Application.Revaluations.DTOs;

public sealed record UpdateAssetRevaluationSettingsRequest(
    Guid RevaluationSurplusAccountId,
    Guid RevaluationDeficitAccountId,
    Guid ImpairmentLossAccountId,
    Guid ImpairmentReversalAccountId);