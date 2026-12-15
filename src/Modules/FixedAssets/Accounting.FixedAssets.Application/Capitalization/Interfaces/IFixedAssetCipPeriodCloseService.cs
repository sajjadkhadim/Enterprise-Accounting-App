using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipPeriodCloseService
{
    Task<FixedAssetCipPeriodCloseResponse> ClosePeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CloseFixedAssetCipPeriodRequest request,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipPeriodCloseResponse?> GetCloseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default);
}