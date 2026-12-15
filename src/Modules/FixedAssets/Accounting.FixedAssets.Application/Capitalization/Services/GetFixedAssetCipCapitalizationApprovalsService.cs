using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class GetFixedAssetCipCapitalizationApprovalsService
{
    private readonly IFixedAssetCipCapitalizationApprovalRepository
        _approvalRepository;

    public GetFixedAssetCipCapitalizationApprovalsService(
        IFixedAssetCipCapitalizationApprovalRepository approvalRepository)
    {
        _approvalRepository = approvalRepository;
    }

    public async Task<IReadOnlyList<FixedAssetCipCapitalizationApprovalResponse>>
        ExecuteAsync(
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
                "Tenant, company, and project IDs are required.");
        }

        var approvals = await _approvalRepository.GetByProjectAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return approvals.Select(approval =>
            new FixedAssetCipCapitalizationApprovalResponse(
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
                approval.ConsumedAtUtc))
            .ToList();
    }
}