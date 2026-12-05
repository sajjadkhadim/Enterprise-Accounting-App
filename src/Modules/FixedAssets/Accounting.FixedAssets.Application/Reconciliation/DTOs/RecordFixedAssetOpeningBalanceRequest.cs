namespace Accounting.FixedAssets.Application.Reconciliation.DTOs;

public sealed record RecordFixedAssetOpeningBalanceRequest(
    Guid FixedAssetId,
    DateOnly EffectiveDate);