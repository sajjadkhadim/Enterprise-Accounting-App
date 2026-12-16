using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipProjectBudgetService
    : IFixedAssetCipProjectBudgetService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipBudgetAlertService _budgetAlertService;

    public FixedAssetCipProjectBudgetService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipBudgetAlertService budgetAlertService)
    {
        _projectRepository = projectRepository;
        _budgetAlertService = budgetAlertService;
    }

    public async Task<FixedAssetCipProjectBudgetResponse> SetBudgetAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid projectId,
        decimal approvedBudget,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty ||
            projectId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, user, and project IDs are required.");
        }

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        project.SetApprovedBudget(approvedBudget, userId);

        await _projectRepository.SaveChangesAsync(cancellationToken);

        // Re-evaluate budget utilization after the budget is saved.
        await _budgetAlertService.GenerateAlertsAsync(
            tenantId,
            companyId,
            cancellationToken);

        return MapToResponse(project);
    }

    public async Task<FixedAssetCipProjectBudgetResponse> GetBudgetAsync(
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
            throw new InvalidOperationException("CIP project was not found.");

        if (!project.ApprovedBudget.HasValue)
            throw new InvalidOperationException(
                "No approved budget exists for this CIP project.");

        return MapToResponse(project);
    }

    private static FixedAssetCipProjectBudgetResponse MapToResponse(
        Accounting.FixedAssets.Domain.Capitalization.Entities.FixedAssetCipProject project)
    {
        var approvedBudget = project.ApprovedBudget
            ?? throw new InvalidOperationException(
                "The CIP project has no approved budget.");

        return new FixedAssetCipProjectBudgetResponse(
            project.Id,
            project.ProjectCode,
            project.ProjectName,
            approvedBudget,
            project.TotalAccumulatedCost,
            project.BudgetVariance,
            project.BudgetUtilizationPercentage,
            project.CurrencyCode,
            project.BudgetApprovedByUserId,
            project.BudgetApprovedAtUtc,
            project.TotalAccumulatedCost > approvedBudget);
    }
}