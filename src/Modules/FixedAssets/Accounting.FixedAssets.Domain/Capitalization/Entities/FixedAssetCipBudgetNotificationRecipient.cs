using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public sealed class FixedAssetCipBudgetNotificationRecipient : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid SettingsId { get; private set; }
    public Guid UserId { get; private set; }

    private FixedAssetCipBudgetNotificationRecipient() { }

    public FixedAssetCipBudgetNotificationRecipient(
        Guid tenantId,
        Guid companyId,
        Guid settingsId,
        Guid userId) : base(tenantId)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            settingsId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, settings and recipient user IDs are required.");
        }

        CompanyId = companyId;
        SettingsId = settingsId;
        UserId = userId;
    }
}