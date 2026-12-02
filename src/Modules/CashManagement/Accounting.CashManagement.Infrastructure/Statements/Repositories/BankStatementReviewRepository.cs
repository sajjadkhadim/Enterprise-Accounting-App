
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Statements.Repositories;

public sealed class BankStatementReviewRepository
    : IBankStatementReviewRepository
{
    private readonly AppDbContext _context;

    public BankStatementReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BankStatementReview?> GetByStatementIdAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankStatementReview>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.BankStatementId == statementId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<BankStatementReview?> GetForUpdateAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var reviews = await _context.Set<BankStatementReview>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM bank_statement_reviews
                WHERE bank_statement_id = {statementId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .IgnoreQueryFilters()
            .AsTracking()
            .ToListAsync(cancellationToken);

        return reviews.FirstOrDefault();
    }

    public async Task<IReadOnlyList<BankStatementReview>>
        GetPendingApprovalAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid? reviewerUserId = null,
            CancellationToken cancellationToken = default)
    {
        var query = _context.Set<BankStatementReview>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Status == BankStatementReviewStatus.PendingApproval);

        if (reviewerUserId.HasValue)
        {
            query = query.Where(x =>
                x.AssignedReviewerUserId == reviewerUserId.Value);
        }

        return await query
            .OrderBy(x => x.SubmittedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        BankStatementReview review,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankStatementReview>()
            .AddAsync(review, cancellationToken);
    }

    public async Task AddHistoryAsync(
        BankStatementReviewHistory history,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankStatementReviewHistory>()
            .AddAsync(history, cancellationToken);
    }

    public async Task<IReadOnlyList<BankStatementReviewHistory>>
        GetHistoryAsync(
            Guid statementId,
            Guid tenantId,
            Guid companyId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankStatementReviewHistory>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.BankStatementId == statementId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .OrderBy(x => x.PerformedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
