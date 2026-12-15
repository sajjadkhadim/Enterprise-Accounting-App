using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class FixedAssetCipPeriodCloseAuditService
    : IFixedAssetCipPeriodCloseAuditService
{
    private readonly IFixedAssetCipPeriodCloseRepository _closeRepository;
    private readonly IFixedAssetCipPeriodCloseAuditRepository _auditRepository;

    public FixedAssetCipPeriodCloseAuditService(
        IFixedAssetCipPeriodCloseRepository closeRepository,
        IFixedAssetCipPeriodCloseAuditRepository auditRepository)
    {
        _closeRepository = closeRepository;
        _auditRepository = auditRepository;
    }

    public async Task<IReadOnlyList<FixedAssetCipPeriodCloseAuditResponse>>
        GetHistoryAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid fiscalPeriodId,
            CancellationToken cancellationToken = default)
    {
        var periodClose = await _closeRepository.GetByPeriodAsync(
            tenantId,
            companyId,
            accountingBookId,
            fiscalPeriodId,
            cancellationToken);

        if (periodClose is null)
            return Array.Empty<FixedAssetCipPeriodCloseAuditResponse>();

        var audits = await _auditRepository.GetByPeriodCloseAsync(
            tenantId,
            companyId,
            periodClose.Id,
            cancellationToken);

        return audits.Select(x =>
            new FixedAssetCipPeriodCloseAuditResponse(
                x.Id,
                x.PeriodCloseId,
                x.Action,
                x.PerformedByUserId,
                x.PerformedAtUtc,
                x.Comments))
            .ToList();
    }
}