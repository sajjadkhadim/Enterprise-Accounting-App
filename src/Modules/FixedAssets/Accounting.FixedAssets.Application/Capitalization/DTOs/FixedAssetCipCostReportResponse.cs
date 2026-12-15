namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipCostReportResponse(
    Guid CostId,
    Guid CipProjectId,
    string ProjectCode,
    string ProjectName,
    string CostReference,
    string CostCategory,
    string Description,
    DateTime TransactionDateUtc,
    decimal Amount,
    string CurrencyCode,
    string? VendorName,
    string? SourceDocumentReference,
    bool IsCapitalized,
    Guid? CapitalizedFixedAssetId,
    DateTime? CapitalizedAtUtc);