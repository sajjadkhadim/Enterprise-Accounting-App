
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Entities;

public sealed class FixedAssetMaintenanceNotificationSettings : TenantEntity
{
    private FixedAssetMaintenanceNotificationSettings()
    {
    }

    public FixedAssetMaintenanceNotificationSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        bool isEnabled,
        int daysBeforeDue)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.", nameof(accountingBookId));

        if (daysBeforeDue < 0)
            throw new ArgumentOutOfRangeException(nameof(daysBeforeDue));

        Id = Guid.NewGuid();
        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        IsEnabled = isEnabled;
        DaysBeforeDue = daysBeforeDue;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public bool IsEnabled { get; private set; }
    public int DaysBeforeDue { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public void Update(bool isEnabled, int daysBeforeDue)
    {
        if (daysBeforeDue < 0)
            throw new ArgumentOutOfRangeException(nameof(daysBeforeDue));

        IsEnabled = isEnabled;
        DaysBeforeDue = daysBeforeDue;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
