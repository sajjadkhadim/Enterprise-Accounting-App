
using Accounting.FixedAssets.Domain.Impairment.Entities;
using Accounting.FixedAssets.Domain.Impairment.Enums;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;

namespace Accounting.FixedAssets.Application.Impairment.Services;

public sealed class RecordFixedAssetImpairmentHistoryService
{
    private readonly IFixedAssetImpairmentHistoryRepository _repository;

    public RecordFixedAssetImpairmentHistoryService(
        IFixedAssetImpairmentHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentId,
        AssetImpairmentStatus status,
        string action,
        Guid performedByUserId,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var history = new FixedAssetImpairmentHistory(
            tenantId,
            companyId,
            accountingBookId,
            impairmentId,
            status,
            action,
            performedByUserId,
            notes);

        await _repository.AddAsync(history, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
