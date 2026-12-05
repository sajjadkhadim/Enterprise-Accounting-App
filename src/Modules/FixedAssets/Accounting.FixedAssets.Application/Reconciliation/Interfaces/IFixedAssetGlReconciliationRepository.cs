using Accounting.FixedAssets.Application.Reconciliation.DTOs;

namespace Accounting.FixedAssets.Application.Reconciliation.Interfaces;

public interface IFixedAssetGlReconciliationRepository
{
    Task<FixedAssetGlReconciliationResponse> GetReconciliationAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetGlReconciliationQuery query,
        CancellationToken cancellationToken = default);
}