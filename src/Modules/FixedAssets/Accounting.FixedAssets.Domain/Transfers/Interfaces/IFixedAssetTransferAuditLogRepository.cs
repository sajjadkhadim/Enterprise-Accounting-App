
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;

namespace Accounting.FixedAssets.Domain.Transfers.Interfaces;

public interface IFixedAssetTransferAuditLogRepository
{
    Task AddAsync(
        FixedAssetTransferAuditLog auditLog,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetTransferAuditLog>> GetByTransferIdAsync(
        Guid tenantId,
        Guid transferId,
        CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<FixedAssetTransferAuditLog> Items, int TotalCount)>
        GetByTransferIdAsync(
            Guid tenantId,
            Guid transferId,
            int page,
            int pageSize,
            FixedAssetTransferAuditAction? action = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default);    
}
