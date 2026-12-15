
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipReconciliationDashboardService : IFixedAssetCipReconciliationDashboardService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetCipCapitalizationApprovalRepository _approvalRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCipFinancialReconciliationService _reconciliationService;

    public FixedAssetCipReconciliationDashboardService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetCipCapitalizationApprovalRepository approvalRepository,
        IFixedAssetRepository assetRepository,
        IFixedAssetCipFinancialReconciliationService reconciliationService)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
        _approvalRepository = approvalRepository;
        _assetRepository = assetRepository;
        _reconciliationService = reconciliationService;
    }

    public async Task<FixedAssetCipReconciliationDashboardResponse>
        GetDashboardAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid fiscalPeriodId,
            CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            fiscalPeriodId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and fiscal period IDs are required.");
        }

        var projects = await _projectRepository.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        var openProjects = 0;
        var completedProjects = 0;
        var pendingApprovalProjects = 0;
        var approvedProjects = 0;
        var capitalizedProjects = 0;
        var reconciledProjects = 0;
        var unreconciledProjects = 0;

        decimal totalAccumulatedCost = 0m;
        decimal totalApprovedCapitalizationAmount = 0m;
        decimal totalCapitalizedAssetCost = 0m;

        var accumulatedCostByCurrency =
            new Dictionary<string, decimal>(
                StringComparer.OrdinalIgnoreCase);

        foreach (var project in projects)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var costs = await _costRepository.GetByProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            var approvals = await _approvalRepository.GetByProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            var projectCost = decimal.Round(
                costs.Sum(x => x.Amount), 2);

            totalAccumulatedCost += projectCost;

            if (!accumulatedCostByCurrency.ContainsKey(
                project.CurrencyCode))
            {
                accumulatedCostByCurrency[project.CurrencyCode] = 0m;
            }

            accumulatedCostByCurrency[project.CurrencyCode] +=
                projectCost;

            if (string.Equals(
                project.Status,
                "Open",
                StringComparison.OrdinalIgnoreCase))
            {
                openProjects++;
            }
            else if (string.Equals(
                project.Status,
                "Completed",
                StringComparison.OrdinalIgnoreCase))
            {
                completedProjects++;
            }
            else if (string.Equals(
                project.Status,
                "Capitalized",
                StringComparison.OrdinalIgnoreCase))
            {
                capitalizedProjects++;
            }

            if (approvals.Any(x => x.Status == "Pending"))
                pendingApprovalProjects++;

            var approvedApproval = approvals
                .Where(x => x.Status == "Approved")
                .OrderByDescending(x => x.RequestedAtUtc)
                .FirstOrDefault();

            if (approvedApproval is not null)
            {
                approvedProjects++;
                totalApprovedCapitalizationAmount +=
                    approvedApproval.RequestedAmount;
            }

            if (!string.Equals(
                project.Status,
                "Capitalized",
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var consumedApproval = approvals.FirstOrDefault(x =>
                x.CapitalizedFixedAssetId.HasValue &&
                x.ConsumedAtUtc.HasValue &&
                x.CapitalizationJournalEntryId.HasValue);

            if (consumedApproval is null)
            {
                unreconciledProjects++;
                continue;
            }

            var asset = await _assetRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                consumedApproval.CapitalizedFixedAssetId!.Value,
                cancellationToken);

            if (asset is not null)
                totalCapitalizedAssetCost += asset.AcquisitionCost;

            try
            {
                var reconciliation =
                    await _reconciliationService.ReconcileProjectAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        fiscalPeriodId,
                        project.Id,
                        cancellationToken);

                if (reconciliation.IsReconciled)
                    reconciledProjects++;
                else
                    unreconciledProjects++;
            }
            catch (InvalidOperationException)
            {
                unreconciledProjects++;
            }
        }

        return new FixedAssetCipReconciliationDashboardResponse(
            projects.Count,
            openProjects,
            completedProjects,
            pendingApprovalProjects,
            approvedProjects,
            capitalizedProjects,
            reconciledProjects,
            unreconciledProjects,
            totalAccumulatedCost,
            totalApprovedCapitalizationAmount,
            totalCapitalizedAssetCost,
            accumulatedCostByCurrency,
            DateTime.UtcNow);
    }
}
