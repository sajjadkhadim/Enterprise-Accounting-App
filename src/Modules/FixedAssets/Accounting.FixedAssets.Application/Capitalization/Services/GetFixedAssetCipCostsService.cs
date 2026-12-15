
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class GetFixedAssetCipCostsService
{
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetCipProjectRepository _projectRepository;

    public GetFixedAssetCipCostsService(
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetCipProjectRepository projectRepository)
    {
        _costRepository = costRepository;
        _projectRepository = projectRepository;
    }

    public async Task<IReadOnlyList<FixedAssetCipCostResponse>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (cipProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            cipProjectId,
            cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        var costs = await _costRepository.GetByProjectAsync(
            tenantId,
            companyId,
            cipProjectId,
            cancellationToken);

        return costs
            .Select(FixedAssetCipCostResponse.FromEntity)
            .ToList();
    }
}
