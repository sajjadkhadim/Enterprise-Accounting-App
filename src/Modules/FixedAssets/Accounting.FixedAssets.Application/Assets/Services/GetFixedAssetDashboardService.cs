
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Interfaces;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class GetFixedAssetDashboardService
{
    private readonly IFixedAssetDashboardRepository _repository;

    public GetFixedAssetDashboardService(
        IFixedAssetDashboardRepository repository)
    {
        _repository = repository;
    }

    public async Task<FixedAssetDashboardResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        return await _repository.GetDashboardAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);
    }
}
