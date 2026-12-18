
namespace Accounting.Purchasing.Domain.Requisitions.Entities;

public sealed class PurchaseRequisitionLine
{
    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public int LineNumber { get; private set; }
    public string ItemDescription { get; private set; } = string.Empty;
    public string? ItemCode { get; private set; }
    public decimal RequestedQuantity { get; private set; }
    public string UnitOfMeasure { get; private set; } = string.Empty;
    public decimal? EstimatedUnitPrice { get; private set; }
    public string? CurrencyCode { get; private set; }
    public DateTime? RequiredDateUtc { get; private set; }
    public string? Notes { get; private set; }

    private PurchaseRequisitionLine() { }

    public PurchaseRequisitionLine(
        Guid companyId,
        int lineNumber,
        string itemDescription,
        decimal requestedQuantity,
        string unitOfMeasure,
        decimal? estimatedUnitPrice = null,
        string? currencyCode = null,
        DateTime? requiredDateUtc = null,
        string? itemCode = null,
        string? notes = null)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (lineNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(lineNumber));

        if (string.IsNullOrWhiteSpace(itemDescription))
            throw new ArgumentException("Item description is required.");

        if (requestedQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(requestedQuantity));

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure is required.");

        if (estimatedUnitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedUnitPrice));

        if (estimatedUnitPrice.HasValue &&
            string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException(
                "Currency code is required when an estimated price is provided.");

        if (currencyCode is not null && currencyCode.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain 3 characters.");

        Id = Guid.NewGuid();
        CompanyId = companyId;
        LineNumber = lineNumber;
        ItemDescription = itemDescription.Trim();
        RequestedQuantity = requestedQuantity;
        UnitOfMeasure = unitOfMeasure.Trim();
        EstimatedUnitPrice = estimatedUnitPrice;
        CurrencyCode = currencyCode?.Trim().ToUpperInvariant();
        RequiredDateUtc = requiredDateUtc;
        ItemCode = Normalize(itemCode);
        Notes = Normalize(notes);
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
