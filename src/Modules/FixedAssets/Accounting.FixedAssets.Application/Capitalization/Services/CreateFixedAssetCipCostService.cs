
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class CreateFixedAssetCipCostService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetCipBudgetAlertService _budgetAlertService;

    public CreateFixedAssetCipCostService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetCipBudgetAlertService budgetAlertService)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
        _budgetAlertService = budgetAlertService;
    }

    public async Task<FixedAssetCipCostResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid cipProjectId,
        CreateFixedAssetCipCostRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (cipProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            cipProjectId,
            cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        if (!string.Equals(
            project.CurrencyCode,
            request.CurrencyCode?.Trim(),
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Cost currency must match the project currency ({project.CurrencyCode}).");
        }

        var cost = new FixedAssetCipCost(
            tenantId,
            companyId,
            cipProjectId,
            request.CostReference,
            request.CostCategory,
            request.Description,
            request.TransactionDateUtc,
            request.Amount,
            request.CurrencyCode ?? "AED",
            request.VendorName,
            request.SourceDocumentReference);

        // The domain method rejects costs for projects that are not open.
        project.AddAccumulatedCost(request.Amount);

        await _costRepository.AddAsync(cost, cancellationToken);

        // Both repositories use the same scoped AppDbContext.
        // This SaveChanges persists the new cost and updated project together.
        await _projectRepository.SaveChangesAsync(cancellationToken);

        // Generate budget alerts after the cost and project update are persisted.
        await _budgetAlertService.GenerateAlertsAsync(
            tenantId,
            companyId,
            cancellationToken);


        return FixedAssetCipCostResponse.FromEntity(cost);
    }
}
