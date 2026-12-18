
using Accounting.Infrastructure.Persistence.Context;
using Accounting.Purchasing.Domain.Approvals.Entities;
using Accounting.Purchasing.Domain.Approvals.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Purchasing.Infrastructure.Approvals.Repositories;

public sealed class ApprovalWorkflowRepository : IApprovalWorkflowRepository
{
    private readonly AppDbContext _context;

    public ApprovalWorkflowRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<ApprovalWorkflow?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid workflowId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<ApprovalWorkflow>()
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(
                x => x.Id == workflowId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public Task<ApprovalWorkflow?> GetByDocumentAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<ApprovalWorkflow>()
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.DocumentType == documentType &&
                     x.DocumentId == documentId,
                cancellationToken);
    }

    public async Task AddAsync(
        ApprovalWorkflow workflow,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<ApprovalWorkflow>()
            .AddAsync(workflow, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
