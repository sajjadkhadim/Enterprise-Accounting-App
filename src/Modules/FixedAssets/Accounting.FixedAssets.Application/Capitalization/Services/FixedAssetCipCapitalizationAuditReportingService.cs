using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipCapitalizationAuditReportingService
    : IFixedAssetCipCapitalizationAuditReportingService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipReportingService _cipReportingService;
    private readonly IFixedAssetCipCapitalizationApprovalService _approvalService;

    public FixedAssetCipCapitalizationAuditReportingService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipReportingService cipReportingService,
        IFixedAssetCipCapitalizationApprovalService approvalService)
    {
        _projectRepository = projectRepository;
        _cipReportingService = cipReportingService;
        _approvalService = approvalService;
    }

    public async Task<FixedAssetCipCapitalizationAuditReportResponse>
        GetProjectAuditAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            projectId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant ID, company ID, and project ID are required.");
        }

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        if (project is null)
            throw new InvalidOperationException(
                "The specified CIP project was not found.");

        var costs = await _cipReportingService.GetProjectCostsAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        var approvals = await _approvalService.GetByProjectAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return new FixedAssetCipCapitalizationAuditReportResponse(
            project.Id,
            project.ProjectCode,
            project.ProjectName,
            project.TotalAccumulatedCost,
            project.CurrencyCode,
            project.Status,
            costs,
            approvals);
    }
}