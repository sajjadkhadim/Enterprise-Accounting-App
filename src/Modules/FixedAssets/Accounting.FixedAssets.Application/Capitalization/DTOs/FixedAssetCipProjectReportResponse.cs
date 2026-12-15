namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipProjectReportResponse(
    Guid ProjectId,
    Guid CompanyId,
    string ProjectCode,
    string ProjectName,
    string? Description,
    DateTime StartDateUtc,
    DateTime? ExpectedCompletionDateUtc,
    DateTime? ActualCompletionDateUtc,
    decimal TotalAccumulatedCost,
    string CurrencyCode,
    string Status,
    int CostCount,
    bool IsReadyForCapitalization,
    Guid? CapitalizedFixedAssetId);