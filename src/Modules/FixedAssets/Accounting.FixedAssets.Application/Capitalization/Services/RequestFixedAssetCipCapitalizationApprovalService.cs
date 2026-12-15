using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class RequestFixedAssetCipCapitalizationApprovalService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetCipCapitalizationApprovalRepository _approvalRepository;

    public RequestFixedAssetCipCapitalizationApprovalService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetCipCapitalizationApprovalRepository approvalRepository)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
        _approvalRepository = approvalRepository;
    }

    public async Task<FixedAssetCipCapitalizationApprovalResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        RequestFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (userId == Guid.Empty)
            throw new ArgumentException("Requesting user ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.ProjectId == Guid.Empty)
            throw new ArgumentException("CIP project ID is required.");

        var project = await _projectRepository.GetByIdAsync(
            tenantId,
            companyId,
            request.ProjectId,
            cancellationToken);

        if (project is null)
            throw new InvalidOperationException("CIP project was not found.");

        if (project.Status != "Completed")
            throw new InvalidOperationException(
                "Only completed CIP projects can be submitted for capitalization approval.");

        var costs = await _costRepository.GetByProjectAsync(
            tenantId,
            companyId,
            project.Id,
            cancellationToken);

        if (costs.Count == 0)
            throw new InvalidOperationException(
                "The CIP project has no recorded costs.");

        if (costs.Any(cost => cost.IsCapitalized))
            throw new InvalidOperationException(
                "The CIP project contains costs that have already been capitalized.");

        if (costs.Any(cost => !string.Equals(
            cost.CurrencyCode,
            project.CurrencyCode,
            StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "All CIP costs must use the project's currency.");
        }

        var totalCost = costs.Sum(cost => cost.Amount);

        if (totalCost <= 0 || totalCost != project.TotalAccumulatedCost)
            throw new InvalidOperationException(
                "The accumulated project cost does not match its recorded costs.");

        var existingApprovals = await _approvalRepository.GetByProjectAsync(
            tenantId,
            companyId,
            project.Id,
            cancellationToken);

        if (existingApprovals.Any(approval => approval.Status == "Pending"))
            throw new InvalidOperationException(
                "A pending capitalization approval request already exists for this project.");

        var approval = new FixedAssetCipCapitalizationApproval(
            tenantId,
            companyId,
            project.Id,
            totalCost,
            project.CurrencyCode,
            userId,
            DateTime.UtcNow);

        await _approvalRepository.AddAsync(
            approval,
            cancellationToken);

        await _approvalRepository.SaveChangesAsync(cancellationToken);

        return new FixedAssetCipCapitalizationApprovalResponse(
            approval.Id,
            approval.CipProjectId,
            approval.RequestedAmount,
            approval.CurrencyCode,
            approval.RequestedByUserId,
            approval.RequestedAtUtc,
            approval.Status,
            approval.ReviewedByUserId,
            approval.ReviewedAtUtc,
            approval.ReviewComments,
            approval.CapitalizedFixedAssetId,
            approval.CapitalizationJournalEntryId,
            approval.ConsumedAtUtc);
    }
}