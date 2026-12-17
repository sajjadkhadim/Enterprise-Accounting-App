namespace Accounting.Inventory.Application.StockLedger.DTOs;

public sealed class StockLedgerBackfillResponse
{
    public int OpeningBalanceEntriesCreated { get; set; }

    public int GoodsReceiptEntriesCreated { get; set; }

    public int GoodsIssueEntriesCreated { get; set; }

    public int TotalEntriesCreated =>
        OpeningBalanceEntriesCreated
        + GoodsReceiptEntriesCreated
        + GoodsIssueEntriesCreated;
}