
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsPayable.Infrastructure.CreditNotes.Repositories;

public sealed class SupplierCreditNoteApplicationRepository
    : ISupplierCreditNoteApplicationRepository
{
    private readonly AppDbContext _context;

    public SupplierCreditNoteApplicationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> GetTotalAppliedAmountAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierCreditNoteApplication>()
            .Where(x =>
                x.SupplierCreditNoteId == creditNoteId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .SumAsync(
                x => (decimal?)x.Amount,
                cancellationToken) ?? 0m;
    }

    public async Task<List<SupplierCreditNoteApplication>> GetByCreditNoteIdAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierCreditNoteApplication>()
            .Where(x =>
                x.SupplierCreditNoteId == creditNoteId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId)
            .AsNoTracking()
            .OrderBy(x => x.AppliedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        SupplierCreditNoteApplication application,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<SupplierCreditNoteApplication>()
            .AddAsync(application, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
