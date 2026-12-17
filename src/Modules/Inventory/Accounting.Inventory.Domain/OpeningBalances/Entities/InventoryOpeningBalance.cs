
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.OpeningBalances.Entities;

public sealed class InventoryOpeningBalance : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid InventoryItemId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? WarehouseLocationId { get; private set; }

    public string ReferenceNumber { get; private set; } = string.Empty;
    public DateTime OpeningDateUtc { get; private set; }

    public decimal OpeningQuantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal TotalValue { get; private set; }

    public string CurrencyCode { get; private set; } = "AED";

    public string Status { get; private set; } = "Draft";

    public DateTime? PostedAtUtc { get; private set; }
    public Guid? PostedByUserId { get; private set; }
    public Guid? JournalEntryId { get; private set; }

    private InventoryOpeningBalance()
    {
    }

    public InventoryOpeningBalance(
        Guid tenantId,
        Guid companyId,
        Guid inventoryItemId,
        Guid warehouseId,
        string referenceNumber,
        DateTime openingDateUtc,
        decimal openingQuantity,
        decimal unitCost,
        string currencyCode = "AED",
        Guid? warehouseLocationId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item ID is required.");

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID is required.");

        if (warehouseLocationId == Guid.Empty)
            throw new ArgumentException("Warehouse location ID is invalid.");

        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new ArgumentException("Reference number is required.");

        if (openingQuantity <= 0)
            throw new ArgumentException("Opening quantity must be greater than zero.");

        if (unitCost < 0)
            throw new ArgumentException("Unit cost cannot be negative.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        CompanyId = companyId;
        InventoryItemId = inventoryItemId;
        WarehouseId = warehouseId;
        WarehouseLocationId = warehouseLocationId;

        ReferenceNumber = referenceNumber.Trim();
        OpeningDateUtc = openingDateUtc;

        OpeningQuantity = openingQuantity;
        UnitCost = unitCost;
        TotalValue = openingQuantity * unitCost;

        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Status = "Draft";
    }

    public void Post(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Posting user ID is required.");

        if (Status != "Draft")
            throw new InvalidOperationException(
                "Only draft opening balances can be posted.");

        Status = "Posted";
        PostedAtUtc = DateTime.UtcNow;
        PostedByUserId = userId;
    }

    public void LinkJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException(
                "Journal entry ID cannot be empty.",
                nameof(journalEntryId));

        if (Status != "Posted")
            throw new InvalidOperationException(
                "Only posted opening balances can be linked to a journal entry.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already linked to this opening balance.");

        JournalEntryId = journalEntryId;
    }
}
