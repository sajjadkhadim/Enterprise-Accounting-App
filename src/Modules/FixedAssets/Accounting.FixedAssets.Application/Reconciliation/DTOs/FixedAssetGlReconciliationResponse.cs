namespace Accounting.FixedAssets.Application.Reconciliation.DTOs;

public sealed record FixedAssetGlReconciliationResponse(
    Guid AccountingBookId,
    DateOnly AsOfDate,
    string CurrencyCode,
    decimal FixedAssetCost,
    decimal GeneralLedgerAssetCost,
    decimal AssetCostDifference,
    decimal AccumulatedDepreciation,
    decimal GeneralLedgerAccumulatedDepreciation,
    decimal AccumulatedDepreciationDifference,
    decimal NetBookValue,
    decimal GeneralLedgerNetBookValue,
    decimal NetBookValueDifference,
    bool IsReconciled,
    IReadOnlyList<FixedAssetGlReconciliationLineResponse> Lines);

public sealed record FixedAssetGlReconciliationLineResponse(
    Guid AccountId,
    string AccountCode,
    string AccountName,
    string AccountType,
    decimal SubledgerBalance,
    decimal GeneralLedgerBalance,
    decimal Difference,
    bool IsReconciled);