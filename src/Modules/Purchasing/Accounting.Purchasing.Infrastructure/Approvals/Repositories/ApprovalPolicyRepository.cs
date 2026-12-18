
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Approvals.Entities;
using Accounting.Purchasing.Domain.Approvals.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Approvals.Repositories;

public sealed class ApprovalPolicyRepository : IApprovalPolicyRepository
{
    private readonly AppDbContext _context;

    public ApprovalPolicyRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<ApprovalPolicy?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<ApprovalPolicy>()
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(
                x => x.Id == policyId
                    && x.TenantId == tenantId
                    && x.CompanyId == companyId,
                cancellationToken);
    }

    public Task<ApprovalPolicy?> GetActiveByDocumentTypeAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<ApprovalPolicy>()
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.DocumentType == documentType
                    && x.IsActive,
                cancellationToken);
    }

    public async Task AddAsync(
        ApprovalPolicy policy,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<ApprovalPolicy>()
            .AddAsync(policy, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
