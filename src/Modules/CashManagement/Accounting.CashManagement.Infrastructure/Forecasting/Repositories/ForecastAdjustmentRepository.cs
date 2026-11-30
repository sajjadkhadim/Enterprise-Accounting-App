using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Accounting.CashManagement.Domain.Forecasting.Enums;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.GeneralLedger.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Forecasting.Repositories;

public sealed class ForecastAdjustmentRepository
    : IForecastAdjustmentRepository
{
    private readonly AppDbContext _context;

    public ForecastAdjustmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ForecastAdjustment?> GetByIdAsync(
        Guid adjustmentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<ForecastAdjustment>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == adjustmentId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<ForecastAdjustment?> GetForUpdateAsync(
        Guid adjustmentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var adjustments = await _context.Set<ForecastAdjustment>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM forecast_adjustments
                WHERE id = {adjustmentId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .IgnoreQueryFilters()
            .AsTracking()
            .ToListAsync(cancellationToken);

        return adjustments.SingleOrDefault();
    }

    public async Task<bool> ExistsByReferenceAsync(
        string reference,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<ForecastAdjustment>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId &&
                     x.Reference == reference,
                cancellationToken);
    }

    public async Task AddAsync(
        ForecastAdjustment adjustment,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<ForecastAdjustment>()
            .AddAsync(adjustment, cancellationToken);
    }

    public async Task<IReadOnlyList<ForecastAdjustment>> GetApprovedAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<ForecastAdjustment>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.Status == ForecastAdjustmentStatus.Approved &&
                x.ExpectedDate <= forecastEndDate)
            .OrderBy(x => x.ExpectedDate)
            .ThenBy(x => x.Reference)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ForecastAdjustment>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        ForecastAdjustmentStatus? status = null,
        DateOnly? expectedDateFrom = null,
        DateOnly? expectedDateTo = null,
        Guid? bankAccountId = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = BuildSearchQuery(
            tenantId,
            companyId,
            accountingBookId,
            status,
            expectedDateFrom,
            expectedDateTo,
            bankAccountId);

        return await query
            .OrderByDescending(x => x.ExpectedDate)
            .ThenByDescending(x => x.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        ForecastAdjustmentStatus? status = null,
        DateOnly? expectedDateFrom = null,
        DateOnly? expectedDateTo = null,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        return await BuildSearchQuery(
                tenantId,
                companyId,
                accountingBookId,
                status,
                expectedDateFrom,
                expectedDateTo,
                bankAccountId)
            .CountAsync(cancellationToken);
    }

    public async Task<bool> AccountingBookIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<AccountingBook>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.Id == accountingBookId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<bool> BankAccountIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankAccount>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.Id == bankAccountId &&
                     x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.AccountingBookId == accountingBookId,
                cancellationToken);
    }
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<ForecastAdjustment> BuildSearchQuery(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        ForecastAdjustmentStatus? status,
        DateOnly? expectedDateFrom,
        DateOnly? expectedDateTo,
        Guid? bankAccountId)
    {
        var query = _context.Set<ForecastAdjustment>()
            .IgnoreQueryFilters()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (expectedDateFrom.HasValue)
            query = query.Where(
                x => x.ExpectedDate >= expectedDateFrom.Value);

        if (expectedDateTo.HasValue)
            query = query.Where(
                x => x.ExpectedDate <= expectedDateTo.Value);

        if (bankAccountId.HasValue)
            query = query.Where(
                x => x.BankAccountId == bankAccountId.Value);

        return query;
    }
}