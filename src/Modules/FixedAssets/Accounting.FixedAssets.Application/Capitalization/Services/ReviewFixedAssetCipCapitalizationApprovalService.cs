using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class ReviewFixedAssetCipCapitalizationApprovalService
{
    private readonly IFixedAssetCipCapitalizationApprovalRepository _approvalRepository;

    public ReviewFixedAssetCipCapitalizationApprovalService(
        IFixedAssetCipCapitalizationApprovalRepository approvalRepository)
    {
        _approvalRepository = approvalRepository;
    }

    public async Task<FixedAssetCipCapitalizationApprovalResponse> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid approvalId,
        ReviewFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        var approval = await GetApprovalAsync(
            tenantId, companyId, userId, approvalId, cancellationToken);

        approval.Approve(userId, DateTime.UtcNow, request.Comments);

        await _approvalRepository.SaveChangesAsync(cancellationToken);

        return MapResponse(approval);
    }

    public async Task<FixedAssetCipCapitalizationApprovalResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid approvalId,
        ReviewFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        var approval = await GetApprovalAsync(
            tenantId, companyId, userId, approvalId, cancellationToken);

        approval.Reject(
            userId,
            DateTime.UtcNow,
            request.Comments ?? string.Empty);

        await _approvalRepository.SaveChangesAsync(cancellationToken);

        return MapResponse(approval);
    }

    private async Task<Accounting.FixedAssets.Domain.Capitalization.Entities.FixedAssetCipCapitalizationApproval>
        GetApprovalAsync(
            Guid tenantId,
            Guid companyId,
            Guid userId,
            Guid approvalId,
            CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty ||
            userId == Guid.Empty || approvalId == Guid.Empty)
            throw new ArgumentException("Tenant, company, user, and approval IDs are required.");

        var approval = await _approvalRepository.GetByIdAsync(
            tenantId, companyId, approvalId, cancellationToken);

        return approval ?? throw new InvalidOperationException(
            "Capitalization approval request was not found.");
    }

    private static FixedAssetCipCapitalizationApprovalResponse MapResponse(
        Accounting.FixedAssets.Domain.Capitalization.Entities.FixedAssetCipCapitalizationApproval approval)
    {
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