
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class RecordLeaseHistoryService
{
    private readonly IFixedAssetLeaseHistoryRepository _historyRepository;

    public RecordLeaseHistoryService(
        IFixedAssetLeaseHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
    }

    public async Task RecordAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        Accounting.FixedAssets.Domain.Leases.Enums.LeaseStatus status,
        string action,
        Guid userId,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var history = new FixedAssetLeaseHistory(
            tenantId,
            companyId,
            accountingBookId,
            leaseId,
            status,
            action,
            userId,
            notes);

        await _historyRepository.AddAsync(history, cancellationToken);
    }
}
