
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceNotificationRecipient : TenantEntity
{
    private FixedAssetMaintenanceNotificationRecipient()
    {
    }

    public FixedAssetMaintenanceNotificationRecipient(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.", nameof(accountingBookId));

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(userId));

        Id = Guid.NewGuid();
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        UserId = userId;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid UserId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
