
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Insurance.Repositories;

public sealed class FixedAssetInsurancePremiumPaymentRepository
    : IFixedAssetInsurancePremiumPaymentRepository
{
    private readonly AppDbContext _context;

    public FixedAssetInsurancePremiumPaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetInsurancePremiumPayment?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid paymentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsurancePremiumPayment>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Id == paymentId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsurancePremiumPayment>> GetByPolicyAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetInsurancePremiumPayment>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.InsurancePolicyId == policyId)
            .OrderByDescending(x => x.PaymentDate)
            .ThenByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetInsurancePremiumPayment>>
    GetByAccountingBookAndDateRangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        return await _context.Set<FixedAssetInsurancePremiumPayment>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.PaymentDate >= fromDate &&
                x.PaymentDate <= toDate)
            .OrderBy(x => x.PaymentDate)
            .ThenBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetInsurancePremiumPayment payment,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetInsurancePremiumPayment>()
            .AddAsync(payment, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
