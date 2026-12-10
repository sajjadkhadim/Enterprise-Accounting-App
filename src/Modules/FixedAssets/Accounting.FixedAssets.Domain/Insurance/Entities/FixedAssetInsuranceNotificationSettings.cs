using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public sealed class FixedAssetInsuranceNotificationSettings : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }

    public bool RenewalRemindersEnabled { get; private set; }
    public int FirstReminderDays { get; private set; }
    public int SecondReminderDays { get; private set; }
    public int ThirdReminderDays { get; private set; }

    public ICollection<FixedAssetInsuranceNotificationRecipient> Recipients
        { get; private set; } = new List<FixedAssetInsuranceNotificationRecipient>();

    private FixedAssetInsuranceNotificationSettings() { }

    public FixedAssetInsuranceNotificationSettings(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        int firstReminderDays = 90,
        int secondReminderDays = 30,
        int thirdReminderDays = 7) : base(tenantId)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty
            || accountingBookId == Guid.Empty)
            throw new ArgumentException("Tenant, company and accounting book are required.");

        ValidateReminderDays(firstReminderDays, secondReminderDays, thirdReminderDays);

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        RenewalRemindersEnabled = true;
        FirstReminderDays = firstReminderDays;
        SecondReminderDays = secondReminderDays;
        ThirdReminderDays = thirdReminderDays;
    }

    public void Update(
        bool enabled,
        int firstReminderDays,
        int secondReminderDays,
        int thirdReminderDays)
    {
        ValidateReminderDays(firstReminderDays, secondReminderDays, thirdReminderDays);

        RenewalRemindersEnabled = enabled;
        FirstReminderDays = firstReminderDays;
        SecondReminderDays = secondReminderDays;
        ThirdReminderDays = thirdReminderDays;
    }

    public void AddRecipient(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Recipient user ID is required.");

        if (Recipients.Any(x => x.UserId == userId))
            return;

        Recipients.Add(new FixedAssetInsuranceNotificationRecipient(
            TenantId, CompanyId, AccountingBookId, Id, userId));
    }

    public void RemoveRecipient(Guid userId)
    {
        var recipient = Recipients.FirstOrDefault(x => x.UserId == userId);

        if (recipient is not null)
            Recipients.Remove(recipient);
    }

    private static void ValidateReminderDays(int first, int second, int third)
    {
        if (first <= second || second <= third || third < 1)
            throw new ArgumentException(
                "Reminder days must be positive and in descending order.");
    }
}