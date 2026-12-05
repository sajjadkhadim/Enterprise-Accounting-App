namespace Accounting.FixedAssets.Application.Reconciliation.DTOs;

public sealed record RecordFixedAssetBookOpeningBalancesRequest(
    DateOnly EffectiveDate);