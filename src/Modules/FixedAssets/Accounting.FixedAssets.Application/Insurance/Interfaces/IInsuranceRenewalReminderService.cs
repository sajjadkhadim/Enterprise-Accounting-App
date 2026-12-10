namespace Accounting.FixedAssets.Application.Insurance.Interfaces;

public interface IInsuranceRenewalReminderService
{
    Task<int> SendRenewalRemindersAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        CancellationToken cancellationToken = default);
}