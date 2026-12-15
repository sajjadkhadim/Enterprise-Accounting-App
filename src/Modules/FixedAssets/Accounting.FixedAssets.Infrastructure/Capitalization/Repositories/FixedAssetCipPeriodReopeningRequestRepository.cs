using Accounting.FixedAssets.Domain.Capitalization.Entities;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.Infrastructure.Persistence;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;

public sealed class FixedAssetCipPeriodReopeningRequestRepository
    : IFixedAssetCipPeriodReopeningRequestRepository
{
    private readonly AppDbContext _context;

    public FixedAssetCipPeriodReopeningRequestRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetCipPeriodReopeningRequest?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid requestId,
        CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetCipPeriodReopeningRequest>()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                     x.CompanyId == companyId &&
                     x.Id == requestId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetCipPeriodReopeningRequest>>
        GetByPeriodCloseAsync(
            Guid tenantId,
            Guid companyId,
            Guid periodCloseId,
            CancellationToken cancellationToken = default)
    {
        return await _context
            .Set<FixedAssetCipPeriodReopeningRequest>()
            .Where(x => x.TenantId == tenantId &&
                        x.CompanyId == companyId &&
                        x.PeriodCloseId == periodCloseId)
            .OrderByDescending(x => x.RequestedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetCipPeriodReopeningRequest request,
        CancellationToken cancellationToken = default)
    {
        await _context
            .Set<FixedAssetCipPeriodReopeningRequest>()
            .AddAsync(request, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}