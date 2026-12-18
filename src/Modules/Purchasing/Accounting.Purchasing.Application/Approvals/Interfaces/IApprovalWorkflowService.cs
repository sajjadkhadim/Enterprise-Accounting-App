
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Domain.Approvals.Enums;

namespace Accounting.Purchasing.Application.Approvals.Interfaces;

public interface IApprovalWorkflowService
{
    Task<ApprovalWorkflowResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateApprovalWorkflowRequest request,
        CancellationToken cancellationToken = default);

    Task<ApprovalWorkflowResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        CancellationToken cancellationToken = default);

    Task<ApprovalWorkflowResponse?> GetByDocumentAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task<ApprovalWorkflowResponse> ApproveStepAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        Guid approverUserId,
        string? comments = null,
        CancellationToken cancellationToken = default);

    Task<ApprovalWorkflowResponse> RejectStepAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        Guid approverUserId,
        string? comments = null,
        CancellationToken cancellationToken = default);

    Task CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        CancellationToken cancellationToken = default);
}
