using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public class FixedAssetCipCapitalizationApprovalService
    : IFixedAssetCipCapitalizationApprovalService
{
    private readonly RequestFixedAssetCipCapitalizationApprovalService
        _requestService;

    private readonly ReviewFixedAssetCipCapitalizationApprovalService
        _reviewService;

    private readonly GetFixedAssetCipCapitalizationApprovalsService
        _historyService;

    public FixedAssetCipCapitalizationApprovalService(
        RequestFixedAssetCipCapitalizationApprovalService requestService,
        ReviewFixedAssetCipCapitalizationApprovalService reviewService,
        GetFixedAssetCipCapitalizationApprovalsService historyService)
    {
        _requestService = requestService;
        _reviewService = reviewService;
        _historyService = historyService;
    }

    public Task<FixedAssetCipCapitalizationApprovalResponse> RequestApprovalAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        RequestFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        return _requestService.ExecuteAsync(
            tenantId, companyId, userId, request, cancellationToken);
    }

    public Task<FixedAssetCipCapitalizationApprovalResponse> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid approvalId,
        ReviewFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        return _reviewService.ApproveAsync(
            tenantId, companyId, userId, approvalId, request, cancellationToken);
    }

    public Task<FixedAssetCipCapitalizationApprovalResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid approvalId,
        ReviewFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        return _reviewService.RejectAsync(
            tenantId, companyId, userId, approvalId, request, cancellationToken);
    }

    public Task<IReadOnlyList<FixedAssetCipCapitalizationApprovalResponse>>
        GetByProjectAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        return _historyService.ExecuteAsync(
            tenantId, companyId, projectId, cancellationToken);
    }
}