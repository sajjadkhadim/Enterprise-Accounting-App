namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public record CreateFixedAssetCipProjectRequest(
    string ProjectCode,
    string ProjectName,
    DateTime StartDateUtc,
    DateTime? ExpectedCompletionDateUtc = null,
    string? Description = null,
    string CurrencyCode = "AED");