using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipReportingService : IFixedAssetCipReportingService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;

    public FixedAssetCipReportingService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
    }

    public async Task<IReadOnlyList<FixedAssetCipProjectReportResponse>>
        GetProjectsAsync(
            Guid tenantId,
            Guid companyId,
            string? status = null,
            CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var filteredProjects = string.IsNullOrWhiteSpace(status)
            ? projects
            : projects.Where(project =>
                string.Equals(
                    project.Status,
                    status.Trim(),
                    StringComparison.OrdinalIgnoreCase));

        var reports = new List<FixedAssetCipProjectReportResponse>();

        foreach (var project in filteredProjects)
        {
            var costs = await _costRepository.GetByProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            var totalCost = costs.Sum(cost => cost.Amount);

            var isReadyForCapitalization =
                string.Equals(
                    project.Status,
                    "Completed",
                    StringComparison.OrdinalIgnoreCase)
                && costs.Count > 0
                && totalCost > 0
                && costs.All(cost => !cost.IsCapitalized)
                && costs.All(cost =>
                    string.Equals(
                        cost.CurrencyCode,
                        project.CurrencyCode,
                        StringComparison.OrdinalIgnoreCase))
                && totalCost == project.TotalAccumulatedCost;

            var capitalizedAssetId = costs
                .Where(cost => cost.CapitalizedFixedAssetId.HasValue)
                .Select(cost => cost.CapitalizedFixedAssetId)
                .FirstOrDefault();

            reports.Add(new FixedAssetCipProjectReportResponse(
                project.Id,
                project.CompanyId,
                project.ProjectCode,
                project.ProjectName,
                project.Description,
                project.StartDateUtc,
                project.ExpectedCompletionDateUtc,
                project.ActualCompletionDateUtc,
                project.TotalAccumulatedCost,
                project.CurrencyCode,
                project.Status,
                costs.Count,
                isReadyForCapitalization,
                capitalizedAssetId));
        }

        return reports;
    }

    public async Task<IReadOnlyList<FixedAssetCipCostReportResponse>>
        GetProjectCostsAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        if (project is null)
        {
            throw new InvalidOperationException(
                "CIP project was not found.");
        }

        var costs = await _costRepository.GetByProjectAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return costs
            .Select(cost => new FixedAssetCipCostReportResponse(
                cost.Id,
                cost.CipProjectId,
                project.ProjectCode,
                project.ProjectName,
                cost.CostReference,
                cost.CostCategory,
                cost.Description,
                cost.TransactionDateUtc,
                cost.Amount,
                cost.CurrencyCode,
                cost.VendorName,
                cost.SourceDocumentReference,
                cost.IsCapitalized,
                cost.CapitalizedFixedAssetId,
                cost.CapitalizedAtUtc))
            .ToList();
    }
}