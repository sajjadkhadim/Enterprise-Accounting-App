using Accounting.FixedAssets.Application.Capitalization.DTOs;

namespace Accounting.FixedAssets.Application.Capitalization.Interfaces;

public interface IFixedAssetCipCapitalizationApprovalService
{
    Task<FixedAssetCipCapitalizationApprovalResponse> RequestApprovalAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        RequestFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipCapitalizationApprovalResponse> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid approvalId,
        ReviewFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipCapitalizationApprovalResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        Guid approvalId,
        ReviewFixedAssetCipCapitalizationApprovalRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipCapitalizationApprovalResponse>>
        GetByProjectAsync(
            Guid tenantId,
            Guid companyId,
            Guid projectId,
            CancellationToken cancellationToken = default);
}