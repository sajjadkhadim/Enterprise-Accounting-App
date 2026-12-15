
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class GetFixedAssetCipProjectsService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;

    public GetFixedAssetCipProjectsService(
        IFixedAssetCipProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<FixedAssetCipProjectResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (projectId == Guid.Empty)
            throw new ArgumentException("Project ID is required.");

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return project is null
            ? null
            : FixedAssetCipProjectResponse.FromEntity(project);
    }

    public async Task<IReadOnlyList<FixedAssetCipProjectResponse>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        return projects
            .Select(FixedAssetCipProjectResponse.FromEntity)
            .ToList();
    }
}
