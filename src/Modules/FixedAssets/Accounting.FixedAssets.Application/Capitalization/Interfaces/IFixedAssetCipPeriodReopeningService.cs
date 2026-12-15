using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipPeriodReopeningService
{
    Task<FixedAssetCipPeriodReopeningRequestResponse> RequestReopeningAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        RequestFixedAssetCipPeriodReopeningRequest request,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipPeriodReopeningRequestResponse> ApproveRequestAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid requestId,
        ReviewFixedAssetCipPeriodReopeningRequest request,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipPeriodReopeningRequestResponse> RejectRequestAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid requestId,
        ReviewFixedAssetCipPeriodReopeningRequest request,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipPeriodCloseResponse> ExecuteReopeningAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid requestId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipPeriodReopeningRequestResponse>> GetRequestsAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default);
}