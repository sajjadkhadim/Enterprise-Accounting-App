using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Entities;

public sealed class FixedAssetCipBudgetNotificationSettings : TenantEntity
{
    public Guid CompanyId { get; private set; }

    public bool NotificationsEnabled { get; private set; }

    public ICollection<FixedAssetCipBudgetNotificationRecipient> Recipients
        { get; private set; } =
            new List<FixedAssetCipBudgetNotificationRecipient>();

    private FixedAssetCipBudgetNotificationSettings() { }

    public FixedAssetCipBudgetNotificationSettings(
        Guid tenantId,
        Guid companyId) : base(tenantId)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company IDs are required.");

        CompanyId = companyId;
        NotificationsEnabled = true;
    }

    public void SetEnabled(bool enabled)
    {
        NotificationsEnabled = enabled;
    }

    public void AddRecipient(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Recipient user ID is required.");

        if (Recipients.Any(x => x.UserId == userId))
            return;

        Recipients.Add(new FixedAssetCipBudgetNotificationRecipient(
            TenantId, CompanyId, Id, userId));
    }

    public void RemoveRecipient(Guid userId)
    {
        var recipient = Recipients.FirstOrDefault(x => x.UserId == userId);

        if (recipient is not null)
            Recipients.Remove(recipient);
    }
}