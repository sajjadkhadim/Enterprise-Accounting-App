namespace Accounting.FixedAssets.Application.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceReminderService
{
    Task<int> SendAdvanceRemindersAsync(
        DateOnly currentDate,
        CancellationToken cancellationToken = default);
}