
using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public record FixedAssetCipCostResponse(
    Guid Id,
    Guid CipProjectId,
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
    DateTime? CapitalizedAtUtc)
{
    public static FixedAssetCipCostResponse FromEntity(
        FixedAssetCipCost cost)
    {
        return new FixedAssetCipCostResponse(
            cost.Id,
            cost.CipProjectId,
            cost.CostReference,
            cost.CostCategory,
            cost.Description,
            cost.TransactionDateUtc,
            cost.Amount,
            cost.CurrencyCode,
            cost.VendorName,
            cost.SourceDocumentReference,
            cost.IsCapitalized,
            cost.CapitalizedFixedAssetId,
            cost.CapitalizedAtUtc);
    }
}
