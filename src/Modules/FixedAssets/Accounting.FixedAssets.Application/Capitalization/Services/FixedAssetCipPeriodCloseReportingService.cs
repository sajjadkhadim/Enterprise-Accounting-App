using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipPeriodCloseReportingService
    : IFixedAssetCipPeriodCloseReportingService
{
    private readonly IFixedAssetCipPeriodCloseRepository _closeRepository;
    private readonly IFixedAssetCipPeriodCloseAuditRepository _auditRepository;

    public FixedAssetCipPeriodCloseReportingService(
        IFixedAssetCipPeriodCloseRepository closeRepository,
        IFixedAssetCipPeriodCloseAuditRepository auditRepository)
    {
        _closeRepository = closeRepository;
        _auditRepository = auditRepository;
    }

    public async Task<FixedAssetCipPeriodCloseReportResponse?> GetPeriodCloseReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default)
    {
        var close = await _closeRepository.GetByPeriodAsync(
            tenantId,
            companyId,
            accountingBookId,
            fiscalPeriodId,
            cancellationToken);

        if (close is null)
            return null;

        var auditHistory = await _auditRepository.GetByPeriodCloseAsync(
            tenantId,
            companyId,
            close.Id,
            cancellationToken);

        var auditResponses = auditHistory
            .OrderBy(x => x.PerformedAtUtc)
            .Select(x => new FixedAssetCipPeriodCloseAuditResponse(
                x.Id,
                x.PeriodCloseId,
                x.Action,
                x.PerformedByUserId,
                x.PerformedAtUtc,
                x.Comments))
            .ToList();

        return new FixedAssetCipPeriodCloseReportResponse(
            close.Id,
            close.AccountingBookId,
            close.FiscalPeriodId,
            close.ClosedAtUtc,
            close.ClosedByUserId,
            close.TotalProjects,
            close.ReconciledProjects,
            close.TotalAccumulatedCost,
            close.CurrencyCode,
            close.Status,
            close.ClosingComments,
            auditResponses);
    }
}