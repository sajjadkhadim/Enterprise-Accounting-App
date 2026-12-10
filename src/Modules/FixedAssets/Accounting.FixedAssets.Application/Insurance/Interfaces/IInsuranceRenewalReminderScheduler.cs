namespace Accounting.FixedAssets.Application.Insurance.Interfaces;

public interface IInsuranceRenewalReminderScheduler
{
    Task<int> RunDailyAsync(
        DateOnly asOfDate,
        CancellationToken cancellationToken = default);
}