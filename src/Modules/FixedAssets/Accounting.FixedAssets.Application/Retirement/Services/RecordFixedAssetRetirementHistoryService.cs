
using Accounting.FixedAssets.Domain.Retirement.Entities;
using Accounting.FixedAssets.Domain.Retirement.Enums;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class RecordFixedAssetRetirementHistoryService
{
    private readonly IFixedAssetRetirementHistoryRepository _repository;

    public RecordFixedAssetRetirementHistoryService(
        IFixedAssetRetirementHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid retirementId,
        AssetRetirementStatus status,
        string action,
        Guid performedByUserId,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var history = new FixedAssetRetirementHistory(
            tenantId,
            companyId,
            accountingBookId,
            retirementId,
            status,
            action,
            performedByUserId,
            notes);

        await _repository.AddAsync(history, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
