namespace Accounting.FixedAssets.Application.Impairment.DTOs;

public sealed record ConfigureFixedAssetImpairmentAccountsRequest(
    Guid ImpairmentLossAccountId,
    Guid AccumulatedImpairmentAccountId,
    Guid ImpairmentReversalAccountId);