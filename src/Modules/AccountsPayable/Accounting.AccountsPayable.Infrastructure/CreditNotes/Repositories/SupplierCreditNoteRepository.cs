
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsPayable.Domain.Suppliers.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.AccountsPayable.Infrastructure.CreditNotes.Repositories;

public sealed class SupplierCreditNoteRepository
    : ISupplierCreditNoteRepository
{
    private readonly AppDbContext _context;

    public SupplierCreditNoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SupplierCreditNote?> GetByIdAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SupplierCreditNote>()
            .AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == creditNoteId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<SupplierCreditNote?> GetForUpdateAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var creditNote = await _context.Set<SupplierCreditNote>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM supplier_credit_notes
                WHERE id = {creditNoteId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .AsTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (creditNote is null)
            return null;

        await _context.Entry(creditNote)
            .Collection(x => x.Lines)
            .LoadAsync(cancellationToken);

        return creditNote;
    }

    public Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        string creditNoteNumber,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<SupplierCreditNote>()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.CreditNoteNumber == creditNoteNumber,
                cancellationToken);
    }

    public Task<bool> SupplierExistsAsync(
        Guid tenantId,
        Guid companyId,
        Guid supplierId,
        CancellationToken cancellationToken = default)
    {
        return _context.Set<Supplier>()
            .AnyAsync(
                x => x.Id == supplierId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task AddAsync(
        SupplierCreditNote creditNote,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<SupplierCreditNote>()
            .AddAsync(creditNote, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
