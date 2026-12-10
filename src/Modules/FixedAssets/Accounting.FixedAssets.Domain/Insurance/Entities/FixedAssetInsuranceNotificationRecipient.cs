using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsuranceNotificationRecipient : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid NotificationSettingsId { get; private set; }
    public Guid UserId { get; private set; }

    private FixedAssetInsuranceNotificationRecipient() { }

    public FixedAssetInsuranceNotificationRecipient(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid notificationSettingsId,
        Guid userId) : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            notificationSettingsId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All recipient identifiers are required.");
        }

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        NotificationSettingsId = notificationSettingsId;
        UserId = userId;
    }
}