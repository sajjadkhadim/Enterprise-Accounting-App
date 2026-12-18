
using Accounting.Purchasing.Domain.Approvals.Entities;

namespace Accounting.Purchasing.Domain.Approvals.Interfaces;

public interface IApprovalPolicyRepository
{
    Task<ApprovalPolicy?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default);

    Task<ApprovalPolicy?> GetActiveByDocumentTypeAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        ApprovalPolicy policy,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
