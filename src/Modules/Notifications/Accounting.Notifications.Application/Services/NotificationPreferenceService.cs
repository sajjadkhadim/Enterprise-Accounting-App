using Accounting.Application.Abstractions;
using Accounting.Notifications.Application.DTOs;
using Accounting.Notifications.Application.Interfaces;
using Accounting.Notifications.Domain.Entities;
using Accounting.Notifications.Domain.Interfaces;

namespace Accounting.Notifications.Application.Services;

public sealed class NotificationPreferenceService
    : INotificationPreferenceService
{
    private readonly INotificationPreferenceRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationPreferenceService(
        INotificationPreferenceRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task UpdateAsync(
        Guid tenantId,
        Guid userId,
        UpdateNotificationPreferenceRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var preference = await _repository.GetAsync(
                tenantId,
                userId,
                request.Type,
                request.Channel,
                ct);

            if (preference is null)
            {
                preference = new NotificationPreference(
                    tenantId,
                    userId,
                    request.Type,
                    request.Channel,
                    request.IsEnabled);

                await _repository.AddAsync(preference, ct);
            }
            else if (request.IsEnabled)
            {
                preference.Enable();
            }
            else
            {
                preference.Disable();
            }

            await _repository.SaveChangesAsync(ct);
            return preference.Id;
        }, cancellationToken);
    }
}