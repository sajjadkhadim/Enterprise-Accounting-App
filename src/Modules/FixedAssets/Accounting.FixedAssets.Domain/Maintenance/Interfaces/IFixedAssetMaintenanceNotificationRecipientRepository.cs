
using Accounting.FixedAssets.Domain.Maintenance.Entities;

namespace Accounting.FixedAssets.Domain.Maintenance.Interfaces;

public interface IFixedAssetMaintenanceNotificationRecipientRepository
{
    Task<IReadOnlyList<FixedAssetMaintenanceNotificationRecipient>> GetByAccountingBookAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetMaintenanceNotificationRecipient?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid recipientId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetMaintenanceNotificationRecipient recipient,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
