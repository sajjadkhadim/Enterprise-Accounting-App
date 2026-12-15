
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public record CreateFixedAssetCipCostRequest(
    string CostReference,
    string CostCategory,
    string Description,
    DateTime TransactionDateUtc,
    decimal Amount,
    string CurrencyCode = "AED",
    string? VendorName = null,
    string? SourceDocumentReference = null);
