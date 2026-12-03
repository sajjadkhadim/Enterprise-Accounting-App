using Accounting.FixedAssets.Domain.Revaluations.Entities;
using Accounting.FixedAssets.Domain.Revaluations.Enums;

namespace Accounting.FixedAssets.Domain.Revaluations.Interfaces;

public interface IAssetRevaluationAuditLogRepository
{
    Task AddAsync(
        AssetRevaluationAuditLog auditLog,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<AssetRevaluationAuditLog> Items, int TotalCount)>
        GetByRevaluationIdAsync(
            Guid tenantId,
            Guid revaluationId,
            int page,
            int pageSize,
            AssetRevaluationAuditAction? action = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default);
}