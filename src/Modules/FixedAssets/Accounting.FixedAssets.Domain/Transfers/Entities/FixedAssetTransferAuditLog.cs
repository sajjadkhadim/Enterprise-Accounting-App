

using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Domain.Transfers.Entities;

public sealed class FixedAssetTransferAuditLog : TenantEntity
{
    public Guid TransferId { get; private set; }
    public FixedAssetTransferAuditAction Action { get; private set; }

    public Guid PerformedByUserId { get; private set; }
    public DateTime PerformedAtUtc { get; private set; }

    public string? Reason { get; private set; }

    public Guid? PreviousCompanyId { get; private set; }
    public Guid? NewCompanyId { get; private set; }

    public Guid? PreviousAccountingBookId { get; private set; }
    public Guid? NewAccountingBookId { get; private set; }

    public Guid? PreviousCategoryId { get; private set; }
    public Guid? NewCategoryId { get; private set; }

    public Guid? SourceJournalEntryId { get; private set; }
    public Guid? DestinationJournalEntryId { get; private set; }

    public Guid? SourceReversalJournalEntryId { get; private set; }
    public Guid? DestinationReversalJournalEntryId { get; private set; }

    private FixedAssetTransferAuditLog()
    {
    }

    public FixedAssetTransferAuditLog(
        Guid tenantId,
        Guid transferId,
        FixedAssetTransferAuditAction action,
        Guid performedByUserId,
        string? reason = null,
        Guid? previousCompanyId = null,
        Guid? newCompanyId = null,
        Guid? previousAccountingBookId = null,
        Guid? newAccountingBookId = null,
        Guid? previousCategoryId = null,
        Guid? newCategoryId = null,
        Guid? sourceJournalEntryId = null,
        Guid? destinationJournalEntryId = null,
        Guid? sourceReversalJournalEntryId = null,
        Guid? destinationReversalJournalEntryId = null) 
        : base(tenantId)
    {

        if (transferId == Guid.Empty)
            throw new ArgumentException("Transfer ID is required.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performing user ID is required.");

        if (!Enum.IsDefined(action))
            throw new ArgumentException("Invalid audit action.");

        if (reason?.Length > 1000)
            throw new ArgumentException("Reason cannot exceed 1000 characters.");

        TransferId = transferId;
        Action = action;
        PerformedByUserId = performedByUserId;
        PerformedAtUtc = DateTime.UtcNow;
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

        PreviousCompanyId = previousCompanyId;
        NewCompanyId = newCompanyId;
        PreviousAccountingBookId = previousAccountingBookId;
        NewAccountingBookId = newAccountingBookId;
        PreviousCategoryId = previousCategoryId;
        NewCategoryId = newCategoryId;

        SourceJournalEntryId = sourceJournalEntryId;
        DestinationJournalEntryId = destinationJournalEntryId;
        SourceReversalJournalEntryId = sourceReversalJournalEntryId;
        DestinationReversalJournalEntryId = destinationReversalJournalEntryId;
    }
}
