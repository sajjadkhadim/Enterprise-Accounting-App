
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class CompleteFixedAssetCipProjectService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;

    public CompleteFixedAssetCipProjectService(
        IFixedAssetCipProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<FixedAssetCipProjectResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid projectId,
        DateTime actualCompletionDateUtc,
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

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        project.Complete(actualCompletionDateUtc);

        await _projectRepository.SaveChangesAsync(cancellationToken);

        return FixedAssetCipProjectResponse.FromEntity(project);
    }
}
