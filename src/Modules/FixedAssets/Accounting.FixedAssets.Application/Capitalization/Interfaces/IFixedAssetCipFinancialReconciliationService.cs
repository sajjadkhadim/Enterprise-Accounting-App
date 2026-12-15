
using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipFinancialReconciliationService
{
    Task<FixedAssetCipFinancialReconciliationResponse> ReconcileProjectAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        Guid projectId,
        CancellationToken cancellationToken = default);
}
