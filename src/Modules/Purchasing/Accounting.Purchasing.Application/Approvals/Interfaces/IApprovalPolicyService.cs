
using Accounting.Purchasing.Application.Approvals.DTOs;

namespace Accounting.Purchasing.Application.Approvals.Interfaces;

public interface IApprovalPolicyService
{
    Task<ApprovalPolicyResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        SaveApprovalPolicyRequest request,
        CancellationToken cancellationToken = default);

    Task<ApprovalPolicyResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<ApprovalPolicyResponse?> GetActiveByDocumentTypeAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        CancellationToken cancellationToken = default);

    Task<ApprovalPolicyResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        SaveApprovalPolicyRequest request,
        CancellationToken cancellationToken = default);

    Task<ApprovalPolicyResponse> ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<ApprovalPolicyResponse> DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default);
}
