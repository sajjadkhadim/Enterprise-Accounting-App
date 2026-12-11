
using Accounting.FixedAssets.Domain.Disposal.Enums;

namespace Accounting.FixedAssets.Application.Disposal.DTOs;

public sealed record FixedAssetDisposalReportResponse(
    int TotalDisposals,
    decimal TotalOriginalCost,
    decimal TotalAccumulatedDepreciation,
    decimal TotalAccumulatedImpairment,
    decimal TotalNetBookValue,
    decimal TotalDisposalProceeds,
    decimal TotalDisposalCosts,
    decimal TotalGainOrLoss,
    string CurrencyCode,
    IReadOnlyList<FixedAssetDisposalMethodSummary> ByMethod,
    IReadOnlyList<FixedAssetDisposalStatusSummary> ByStatus);

public sealed record FixedAssetDisposalMethodSummary(
    AssetDisposalMethod DisposalMethod,
    int Count,
    decimal TotalNetBookValue,
    decimal TotalGainOrLoss);

public sealed record FixedAssetDisposalStatusSummary(
    AssetDisposalStatus Status,
    int Count,
    decimal TotalNetBookValue,
    decimal TotalGainOrLoss);
