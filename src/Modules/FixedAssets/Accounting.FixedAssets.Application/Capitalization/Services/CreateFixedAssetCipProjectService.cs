
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class CreateFixedAssetCipProjectService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;

    public CreateFixedAssetCipProjectService(
        IFixedAssetCipProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<FixedAssetCipProjectResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        CreateFixedAssetCipProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.ProjectCode))
            throw new ArgumentException("Project code is required.");

        var projectCode = request.ProjectCode.Trim();

        var existingProject = await _projectRepository.GetByCodeAsync(
            tenantId,
            companyId,
            projectCode,
            cancellationToken);

        if (existingProject is not null)
            throw new InvalidOperationException(
                "A CIP project with this code already exists.");

        var project = new FixedAssetCipProject(
            tenantId,
            companyId,
            projectCode,
            request.ProjectName,
            request.CurrencyCode,
            request.StartDateUtc,
            request.ExpectedCompletionDateUtc,
            request.Description);

        await _projectRepository.AddAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        return FixedAssetCipProjectResponse.FromEntity(project);
    }
}
