
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class GetAssetRevaluationAuditHistoryService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditLogRepository;

    public GetAssetRevaluationAuditHistoryService(
        IAssetRevaluationRepository revaluationRepository,
        IAssetRevaluationAuditLogRepository auditLogRepository)
    {
        _revaluationRepository = revaluationRepository;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<AssetRevaluationAuditHistoryResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        int page = 1,
        int pageSize = 20,
        AssetRevaluationAuditAction? action = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty)
            throw new ArgumentException("All identifiers are required.");

        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(
                nameof(pageSize), "Page size must be between 1 and 200.");

        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
            throw new ArgumentException(
                "From date cannot be later than to date.");

        var revaluation = await _revaluationRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            cancellationToken);

        if (revaluation is null)
            throw new InvalidOperationException(
                "Asset revaluation was not found.");

        var (items, totalCount) =
            await _auditLogRepository.GetByRevaluationIdAsync(
                tenantId,
                revaluationId,
                page,
                pageSize,
                action,
                fromDate,
                toDate,
                cancellationToken);

        var responses = items.Select(x =>
            new AssetRevaluationAuditLogResponse(
                x.Id,
                x.RevaluationId,
                x.Action,
                x.PerformedByUserId,
                x.PerformedAtUtc,
                x.Reason,
                x.PreviousCarryingValue,
                x.NewCarryingValue,
                x.JournalEntryId))
            .ToList();

        return new AssetRevaluationAuditHistoryResponse(
            revaluationId,
            responses,
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize));
    }
}
