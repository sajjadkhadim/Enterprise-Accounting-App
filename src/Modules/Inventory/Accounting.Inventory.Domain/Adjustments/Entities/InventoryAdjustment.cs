
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.Adjustments.Entities;

public sealed class InventoryAdjustment : TenantEntity
{
    private readonly List<InventoryAdjustmentLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public string AdjustmentNumber { get; private set; } = string.Empty;
    public Guid WarehouseId { get; private set; }
    public DateTime AdjustmentDateUtc { get; private set; }
    public string AdjustmentType { get; private set; } = string.Empty;
    public string Reason { get; private set; } = string.Empty;
    public string CurrencyCode { get; private set; } = "AED";
    public string Status { get; private set; } = "Draft";
    public DateTime? PostedAtUtc { get; private set; }
    public Guid? PostedByUserId { get; private set; }
    public Guid? JournalEntryId { get; private set; }
    public IReadOnlyCollection<InventoryAdjustmentLine> Lines =>
        _lines.AsReadOnly();

    private InventoryAdjustment() { }

    public InventoryAdjustment(
        Guid tenantId,
        Guid companyId,
        string adjustmentNumber,
        Guid warehouseId,
        DateTime adjustmentDateUtc,
        string adjustmentType,
        string reason,
        string currencyCode = "AED")
        : base(tenantId)
    {
        if (companyId == Guid.Empty || warehouseId == Guid.Empty)
            throw new ArgumentException(
                "Company and warehouse IDs are required.");

        if (string.IsNullOrWhiteSpace(adjustmentNumber))
            throw new ArgumentException(
                "Adjustment number is required.");

        if (adjustmentType != "Increase" &&
            adjustmentType != "Decrease")
            throw new ArgumentException(
                "Adjustment type must be Increase or Decrease.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException(
                "Adjustment reason is required.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException(
                "Currency code is required.");

        CompanyId = companyId;
        AdjustmentNumber = adjustmentNumber.Trim();
        WarehouseId = warehouseId;
        AdjustmentDateUtc = adjustmentDateUtc;
        AdjustmentType = adjustmentType;
        Reason = reason.Trim();
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
    }

    public void AddLine(InventoryAdjustmentLine line)
    {
        if (Status != "Draft")
            throw new InvalidOperationException(
                "Lines can only be added to draft adjustments.");

        ArgumentNullException.ThrowIfNull(line);

        if (line.CompanyId != CompanyId ||
            line.WarehouseId != WarehouseId)
            throw new InvalidOperationException(
                "Adjustment line must match the header company and warehouse.");

        if (_lines.Any(x =>
            x.InventoryItemId == line.InventoryItemId &&
            x.WarehouseLocationId == line.WarehouseLocationId))
            throw new InvalidOperationException(
                "A line for this item and warehouse location already exists.");

        _lines.Add(line);
    }

    public void Post(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft inventory adjustments can be posted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "An inventory adjustment must contain at least one line.");

        Status = "Posted";
        PostedAtUtc = DateTime.UtcNow;
        PostedByUserId = userId;
    }

    public void LinkJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (Status != "Posted")
            throw new InvalidOperationException(
                "A journal can only be linked to a posted inventory adjustment.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already linked to this inventory adjustment.");

        JournalEntryId = journalEntryId;
    }
}
