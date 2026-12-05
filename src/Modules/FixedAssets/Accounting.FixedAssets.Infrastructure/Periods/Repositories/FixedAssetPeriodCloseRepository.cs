using Accounting.FixedAssets.Application.Periods.DTOs;
using Accounting.FixedAssets.Application.Periods.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Entities;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.FixedAssets.Domain.Disposal.Entities;
using Accounting.FixedAssets.Domain.Transfers.Entities;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetPeriodCloseRepository
    : IFixedAssetPeriodCloseRepository
{
    private readonly AppDbContext _context;

    public FixedAssetPeriodCloseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FixedAssetPeriodCloseReadinessResponse> GetReadinessAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetPeriodCloseReadinessQuery query,
        CancellationToken cancellationToken = default)
    {
        var depreciations = await _context.Set<FixedAssetDepreciation>()
            .CountAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.PeriodEndDate >= query.PeriodStartDate &&
                x.PeriodEndDate <= query.PeriodEndDate &&
                x.Status == DepreciationEntryStatus.Draft,
                cancellationToken);

        var transfers = await _context.Set<FixedAssetTransfer>()
            .CountAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.TransferDate >= query.PeriodStartDate &&
                x.TransferDate <= query.PeriodEndDate &&
                (x.Status == FixedAssetTransferStatus.PendingApproval ||
                 x.Status == FixedAssetTransferStatus.Approved),
                cancellationToken);

        var disposals = await _context.Set<FixedAssetDisposal>()
            .CountAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.DisposalDate >= query.PeriodStartDate &&
                x.DisposalDate <= query.PeriodEndDate &&
                x.PostedAtUtc == null,
                cancellationToken);

        var reasons = new List<string>();

        if (depreciations > 0)
            reasons.Add(
                $"{depreciations} depreciation entries are still in draft.");

        if (transfers > 0)
            reasons.Add(
                $"{transfers} asset transfers are awaiting completion.");

        if (disposals > 0)
            reasons.Add(
                $"{disposals} asset disposals are awaiting posting.");

        return new FixedAssetPeriodCloseReadinessResponse(
            accountingBookId,
            query.PeriodStartDate,
            query.PeriodEndDate,
            reasons.Count == 0,
            depreciations,
            transfers,
            disposals,
            reasons);
    }
}