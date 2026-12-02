using Accounting.FixedAssets.Domain.Assets.Enums;

namespace Accounting.FixedAssets.Domain.Transfers.Entities;

public sealed class FixedAssetTransfer
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid FixedAssetId { get; private set; }

    public Guid FromCompanyId { get; private set; }
    public Guid ToCompanyId { get; private set; }

    public Guid? FromAccountingBookId { get; private set; }
    public Guid? ToAccountingBookId { get; private set; }

    public DateOnly TransferDate { get; private set; }
    public string? Reason { get; private set; }

    public FixedAssetStatus Status { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }

    private FixedAssetTransfer() { }

    public FixedAssetTransfer(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        Guid fromCompanyId,
        Guid toCompanyId,
        DateOnly transferDate,
        Guid? fromAccountingBookId = null,
        Guid? toAccountingBookId = null,
        string? reason = null)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (fixedAssetId == Guid.Empty)
            throw new ArgumentException("Fixed asset ID is required.");

        if (fromCompanyId == Guid.Empty || toCompanyId == Guid.Empty)
            throw new ArgumentException("Source and destination companies are required.");

        if (fromCompanyId == toCompanyId)
            throw new ArgumentException("Source and destination companies must be different.");

        if (fromAccountingBookId == Guid.Empty || toAccountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book IDs cannot be empty.");

        if (fromAccountingBookId.HasValue != toAccountingBookId.HasValue)
            throw new ArgumentException("Both accounting book IDs must be provided for a book transfer.");

        if (string.IsNullOrWhiteSpace(reason) == false && reason.Trim().Length > 500)
            throw new ArgumentException("Transfer reason cannot exceed 500 characters.");

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        FixedAssetId = fixedAssetId;
        FromCompanyId = fromCompanyId;
        ToCompanyId = toCompanyId;
        FromAccountingBookId = fromAccountingBookId;
        ToAccountingBookId = toAccountingBookId;
        TransferDate = transferDate;
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        Status = FixedAssetStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Post(Guid journalEntryId)
    {
        if (Status != FixedAssetStatus.Draft)
            throw new InvalidOperationException("Only draft transfers can be posted.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        JournalEntryId = journalEntryId;
        Status = FixedAssetStatus.Active;
        PostedAtUtc = DateTime.UtcNow;
    }
}