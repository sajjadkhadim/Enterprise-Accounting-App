
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Maintenance.DTOs;
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;

namespace Accounting.FixedAssets.Application.Maintenance.Services;

public sealed class FixedAssetMaintenanceNotificationRecipientService
    : IFixedAssetMaintenanceNotificationRecipientService
{
    private readonly IFixedAssetMaintenanceNotificationRecipientRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public FixedAssetMaintenanceNotificationRecipientService(
        IFixedAssetMaintenanceNotificationRecipientRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MaintenanceNotificationRecipientDto>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var recipients = await _repository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return recipients.Select(Map).ToList();
    }

    public async Task<MaintenanceNotificationRecipientDto> AddAsync(
        Guid tenantId,
        Guid companyId,
        AddMaintenanceNotificationRecipientRequest request,
        CancellationToken cancellationToken = default)
    {
        FixedAssetMaintenanceNotificationRecipient? recipient = null;

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var existingRecipients = await _repository.GetByAccountingBookAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                ct);

            if (existingRecipients.Any(x => x.UserId == request.UserId))
            {
                throw new InvalidOperationException(
                    "This user is already configured as a maintenance notification recipient.");
            }

            recipient = new FixedAssetMaintenanceNotificationRecipient(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.UserId);

            await _repository.AddAsync(recipient, ct);
            await _repository.SaveChangesAsync(ct);

            return true;
        }, cancellationToken);

        return Map(recipient!);
    }

    public async Task UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid recipientId,
        UpdateMaintenanceNotificationRecipientRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var recipient = await _repository.GetByIdAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                recipientId,
                ct);

            if (recipient is null)
            {
                throw new KeyNotFoundException(
                    "Maintenance notification recipient was not found.");
            }

            if (request.IsActive)
                recipient.Activate();
            else
                recipient.Deactivate();

            await _repository.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);
    }

    private static MaintenanceNotificationRecipientDto Map(
        FixedAssetMaintenanceNotificationRecipient recipient)
    {
        return new MaintenanceNotificationRecipientDto(
            recipient.Id,
            recipient.AccountingBookId,
            recipient.UserId,
            recipient.IsActive,
            recipient.CreatedAtUtc);
    }
}
