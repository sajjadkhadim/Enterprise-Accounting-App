using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Domain.Leases.Entities;

public sealed class FixedAssetLeaseHistory : TenantEntity
{
    private FixedAssetLeaseHistory()
    {
    }

    public FixedAssetLeaseHistory(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        LeaseStatus status,
        string action,
        Guid performedByUserId,
        string? notes = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty || accountingBookId == Guid.Empty ||
            leaseId == Guid.Empty || performedByUserId == Guid.Empty)
            throw new ArgumentException("Company, accounting book, lease, and user are required.");

        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("History action is required.", nameof(action));

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        LeaseId = leaseId;
        Status = status;
        Action = action.Trim();
        PerformedByUserId = performedByUserId;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        PerformedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid LeaseId { get; private set; }

    public LeaseStatus Status { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public Guid PerformedByUserId { get; private set; }
    public string? Notes { get; private set; }

    public DateTime PerformedAtUtc { get; private set; }
    public DateTime? OccurredAt { get; private set; }
}