
using Accounting.Purchasing.Domain.Approvals.Entities;

namespace Accounting.Purchasing.Domain.Approvals.Interfaces;

public interface IApprovalWorkflowRepository
{
    Task<ApprovalWorkflow?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        CancellationToken cancellationToken = default);

    Task<ApprovalWorkflow?> GetByDocumentAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        ApprovalWorkflow workflow,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
