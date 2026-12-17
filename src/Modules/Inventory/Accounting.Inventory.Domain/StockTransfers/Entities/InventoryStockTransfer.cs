
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.StockTransfers.Entities;

public sealed class InventoryStockTransfer : TenantEntity
{
    private readonly List<InventoryStockTransferLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public string TransferNumber { get; private set; } = string.Empty;
    public Guid SourceWarehouseId { get; private set; }
    public Guid DestinationWarehouseId { get; private set; }
    public DateTime TransferDateUtc { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";
    public string Status { get; private set; } = "Draft";
    public DateTime? PostedAtUtc { get; private set; }
    public Guid? PostedByUserId { get; private set; }

    public IReadOnlyCollection<InventoryStockTransferLine> Lines => _lines.AsReadOnly();

    private InventoryStockTransfer() { }

    public InventoryStockTransfer(
        Guid tenantId,
        Guid companyId,
        string transferNumber,
        Guid sourceWarehouseId,
        Guid destinationWarehouseId,
        DateTime transferDateUtc,
        string currencyCode = "AED")
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (sourceWarehouseId == Guid.Empty ||
            destinationWarehouseId == Guid.Empty)
            throw new ArgumentException("Both warehouse IDs are required.");

        if (sourceWarehouseId == destinationWarehouseId)
            throw new ArgumentException(
                "Source and destination warehouses must be different.");

        if (string.IsNullOrWhiteSpace(transferNumber))
            throw new ArgumentException("Transfer number is required.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        CompanyId = companyId;
        TransferNumber = transferNumber.Trim();
        SourceWarehouseId = sourceWarehouseId;
        DestinationWarehouseId = destinationWarehouseId;
        TransferDateUtc = transferDateUtc;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
    }

    public void AddLine(InventoryStockTransferLine line)
    {
        if (Status != "Draft")
            throw new InvalidOperationException(
                "Lines can only be added to draft stock transfers.");

        ArgumentNullException.ThrowIfNull(line);

        if (line.CompanyId != CompanyId ||
            line.SourceWarehouseId != SourceWarehouseId ||
            line.DestinationWarehouseId != DestinationWarehouseId)
            throw new InvalidOperationException(
                "Transfer line details must match the transfer header.");

        if (_lines.Any(x =>
            x.InventoryItemId == line.InventoryItemId &&
            x.SourceWarehouseLocationId == line.SourceWarehouseLocationId &&
            x.DestinationWarehouseLocationId == line.DestinationWarehouseLocationId))
            throw new InvalidOperationException(
                "A line for this item and location combination already exists.");

        _lines.Add(line);
    }

    public void Post(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft stock transfers can be posted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A stock transfer must contain at least one line.");

        Status = "Posted";
        PostedAtUtc = DateTime.UtcNow;
        PostedByUserId = userId;
    }

}
