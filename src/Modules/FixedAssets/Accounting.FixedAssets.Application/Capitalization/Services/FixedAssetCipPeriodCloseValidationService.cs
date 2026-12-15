
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipPeriodCloseValidationService
    : IFixedAssetCipPeriodCloseValidationService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCapitalizationApprovalRepository _approvalRepository;
    private readonly IFixedAssetCipFinancialReconciliationService _reconciliationService;

    public FixedAssetCipPeriodCloseValidationService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCapitalizationApprovalRepository approvalRepository,
        IFixedAssetCipFinancialReconciliationService reconciliationService)
    {
        _projectRepository = projectRepository;
        _approvalRepository = approvalRepository;
        _reconciliationService = reconciliationService;
    }

    public async Task<FixedAssetCipPeriodCloseValidationResponse>
        ValidatePeriodCloseAsync(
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
        var approvedAwaitingCapitalizationProjects = 0;
        var unpostedCapitalizationJournals = 0;
        var reconciledProjects = 0;
        var unreconciledCapitalizedProjects = 0;

        var issues = new List<string>();

        foreach (var project in projects)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var approvals = await _approvalRepository.GetByProjectAsync(
                tenantId,
                companyId,
                project.Id,
                cancellationToken);

            var isOpen = string.Equals(
                project.Status,
                "Open",
                StringComparison.OrdinalIgnoreCase);

            var isCompleted = string.Equals(
                project.Status,
                "Completed",
                StringComparison.OrdinalIgnoreCase);

            var isCapitalized = string.Equals(
                project.Status,
                "Capitalized",
                StringComparison.OrdinalIgnoreCase);

            if (isOpen)
            {
                openProjects++;

                issues.Add(
                    $"CIP project {project.ProjectCode} is still open.");
            }

            if (isCompleted)
            {
                completedProjects++;

                var hasPendingApproval = approvals.Any(x =>
                    string.Equals(
                        x.Status,
                        "Pending",
                        StringComparison.OrdinalIgnoreCase));

                var hasApprovedRequest = approvals.Any(x =>
                    string.Equals(
                        x.Status,
                        "Approved",
                        StringComparison.OrdinalIgnoreCase) &&
                    !x.CapitalizedFixedAssetId.HasValue &&
                    !x.ConsumedAtUtc.HasValue);

                if (hasPendingApproval)
                {
                    pendingApprovalProjects++;

                    issues.Add(
                        $"CIP project {project.ProjectCode} has a pending capitalization approval.");
                }

                if (hasApprovedRequest)
                {
                    approvedAwaitingCapitalizationProjects++;

                    issues.Add(
                        $"CIP project {project.ProjectCode} has an approved request awaiting capitalization.");
                }

                if (!hasPendingApproval && !hasApprovedRequest)
                {
                    issues.Add(
                        $"Completed CIP project {project.ProjectCode} has no outstanding approved capitalization request.");
                }
            }

            if (!isCapitalized)
                continue;

            var consumedApproval = approvals.FirstOrDefault(x =>
                x.CapitalizedFixedAssetId.HasValue &&
                x.ConsumedAtUtc.HasValue &&
                x.CapitalizationJournalEntryId.HasValue);

            if (consumedApproval is null)
            {
                unreconciledCapitalizedProjects++;

                issues.Add(
                    $"Capitalized CIP project {project.ProjectCode} has no valid consumed approval.");

                continue;
            }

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

                if (!reconciliation.CapitalizationJournalIsPosted)
                {
                    unpostedCapitalizationJournals++;

                    issues.Add(
                        $"CIP project {project.ProjectCode} has an unposted capitalization journal.");
                }

                if (reconciliation.IsReconciled)
                {
                    reconciledProjects++;
                }
                else
                {
                    unreconciledCapitalizedProjects++;

                    issues.Add(
                        $"Capitalized CIP project {project.ProjectCode} has reconciliation discrepancies.");
                }
            }
            catch (InvalidOperationException ex)
            {
                unreconciledCapitalizedProjects++;

                issues.Add(
                    $"CIP project {project.ProjectCode} could not be reconciled: {ex.Message}");
            }
        }

        var isReadyToClose =
            openProjects == 0 &&
            pendingApprovalProjects == 0 &&
            approvedAwaitingCapitalizationProjects == 0 &&
            unpostedCapitalizationJournals == 0 &&
            unreconciledCapitalizedProjects == 0 &&
            issues.Count == 0;

        return new FixedAssetCipPeriodCloseValidationResponse(
            accountingBookId,
            fiscalPeriodId,
            projects.Count,
            openProjects,
            completedProjects,
            pendingApprovalProjects,
            approvedAwaitingCapitalizationProjects,
            unpostedCapitalizationJournals,
            reconciledProjects,
            unreconciledCapitalizedProjects,
            isReadyToClose,
            issues,
            DateTime.UtcNow);
    }
}
