
using Accounting.FixedAssets.Application.Insurance.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Accounting.FixedAssets.Infrastructure.BackgroundJobs;

public sealed class InsuranceRenewalReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<InsuranceRenewalReminderBackgroundService> _logger;

    public InsuranceRenewalReminderBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<InsuranceRenewalReminderBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var runImmediately = true;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!runImmediately)
                {
                    var now = DateTime.UtcNow;
                    var nextRun = now.Date.AddDays(1);
                    var delay = nextRun - now;

                    await Task.Delay(delay, stoppingToken);
                }

                runImmediately = false;

                using var scope = _scopeFactory.CreateScope();

                var scheduler = scope.ServiceProvider
                    .GetRequiredService<IInsuranceRenewalReminderScheduler>();

                var count = await scheduler.RunDailyAsync(
                    DateOnly.FromDateTime(DateTime.UtcNow),
                    stoppingToken);

                _logger.LogInformation(
                    "Daily insurance renewal reminder job completed. Created {Count} notifications.",
                    count);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Daily insurance renewal reminder job failed.");
            }
        }
    }
}
