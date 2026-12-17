
using Accounting.Domain.Common.Entities;

namespace Accounting.Inventory.Domain.GoodsIssues.Entities;

public class GoodsIssue : TenantEntity
{
    private readonly List<GoodsIssueLine> _lines = new();

    public Guid CompanyId { get; private set; }
    public string IssueNumber { get; private set; } = string.Empty;
    public Guid WarehouseId { get; private set; }
    public DateTime IssueDateUtc { get; private set; }
    public string IssueReason { get; private set; } = string.Empty;
    public string? ReferenceNumber { get; private set; }
    public string CurrencyCode { get; private set; } = "AED";
    public string Status { get; private set; } = "Draft";
    public DateTime? PostedAtUtc { get; private set; }
    public Guid? PostedByUserId { get; private set; }
    public Guid? JournalEntryId { get; private set; }

    public IReadOnlyCollection<GoodsIssueLine> Lines => _lines.AsReadOnly();

    private GoodsIssue()
    {
    }

    public GoodsIssue(
        Guid tenantId,
        Guid companyId,
        string issueNumber,
        Guid warehouseId,
        DateTime issueDateUtc,
        string issueReason,
        string currencyCode = "AED",
        string? referenceNumber = null) : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID is required.", nameof(warehouseId));

        if (string.IsNullOrWhiteSpace(issueNumber))
            throw new ArgumentException("Issue number is required.", nameof(issueNumber));

        if (string.IsNullOrWhiteSpace(issueReason))
            throw new ArgumentException("Issue reason is required.", nameof(issueReason));

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.", nameof(currencyCode));

        CompanyId = companyId;
        IssueNumber = issueNumber.Trim();
        WarehouseId = warehouseId;
        IssueDateUtc = issueDateUtc;
        IssueReason = issueReason.Trim();
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        ReferenceNumber = string.IsNullOrWhiteSpace(referenceNumber)
            ? null
            : referenceNumber.Trim();
    }

    public void AddLine(GoodsIssueLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != "Draft")
            throw new InvalidOperationException("Only draft issues can be modified.");

        if (line.WarehouseId != WarehouseId)
            throw new InvalidOperationException(
                "All issue lines must belong to the same warehouse.");

        if (_lines.Any(x =>
            x.InventoryItemId == line.InventoryItemId &&
            x.WarehouseLocationId == line.WarehouseLocationId))
        {
            throw new InvalidOperationException(
                "The same inventory item and location cannot appear more than once.");
        }

        _lines.Add(line);
    }

    public void Post(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Posting user ID is required.", nameof(userId));

        if (Status != "Draft")
            throw new InvalidOperationException("Only draft issues can be posted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException("An issue must contain at least one line.");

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
                "A journal can only be linked to a posted goods issue.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already linked to this goods issue.");

        JournalEntryId = journalEntryId;
    }
}
