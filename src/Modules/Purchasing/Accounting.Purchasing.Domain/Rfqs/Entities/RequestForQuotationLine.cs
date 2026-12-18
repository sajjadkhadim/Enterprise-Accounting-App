
namespace Accounting.Purchasing.Domain.Rfqs.Entities;

public sealed class RequestForQuotationLine
{
    public Guid Id { get; private set; }
    public int LineNumber { get; private set; }
    public string ItemDescription { get; private set; }
    public string? ItemCode { get; private set; }
    public decimal RequestedQuantity { get; private set; }
    public string UnitOfMeasure { get; private set; }
    public DateTime? RequiredDateUtc { get; private set; }
    public string? Specifications { get; private set; }

    private RequestForQuotationLine()
    {
        ItemDescription = string.Empty;
        UnitOfMeasure = string.Empty;
    }

    public RequestForQuotationLine(
        int lineNumber,
        string itemDescription,
        decimal requestedQuantity,
        string unitOfMeasure,
        string? itemCode = null,
        DateTime? requiredDateUtc = null,
        string? specifications = null)
    {
        if (lineNumber <= 0)
            throw new ArgumentException("Line number must be positive.");

        if (string.IsNullOrWhiteSpace(itemDescription))
            throw new ArgumentException("Item description is required.");

        if (requestedQuantity <= 0)
            throw new ArgumentException("Requested quantity must be positive.");

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            throw new ArgumentException("Unit of measure is required.");

        Id = Guid.NewGuid();
        LineNumber = lineNumber;
        ItemDescription = itemDescription.Trim();
        RequestedQuantity = requestedQuantity;
        UnitOfMeasure = unitOfMeasure.Trim();
        ItemCode = string.IsNullOrWhiteSpace(itemCode) ? null : itemCode.Trim();
        RequiredDateUtc = requiredDateUtc;
        Specifications = string.IsNullOrWhiteSpace(specifications)
            ? null
            : specifications.Trim();
    }
}
