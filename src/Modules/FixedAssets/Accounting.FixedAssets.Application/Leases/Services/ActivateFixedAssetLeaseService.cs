using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Leases.Enums;
using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class ActivateFixedAssetLeaseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFixedAssetLeaseRepository _leaseRepository;
    private readonly RecordLeaseHistoryService _historyService;

    public ActivateFixedAssetLeaseService(
        IUnitOfWork unitOfWork,
        IFixedAssetLeaseRepository leaseRepository,
        RecordLeaseHistoryService historyService)
    {
        _unitOfWork = unitOfWork;
        _leaseRepository = leaseRepository;
        _historyService = historyService;
    }

    public async Task ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        Guid journalEntryId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            leaseId == Guid.Empty ||
            journalEntryId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Valid tenant, company, accounting book, lease, journal, and user IDs are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var lease = await _leaseRepository.GetByIdAsync(
                tenantId, companyId, accountingBookId, leaseId, ct);

            if (lease is null)
                throw new KeyNotFoundException("Lease was not found.");

            lease.Activate(journalEntryId);

            await _leaseRepository.SaveChangesAsync(ct);

            await _historyService.RecordAsync(
                tenantId,
                companyId,
                accountingBookId,
                leaseId,
                LeaseStatus.Active,
                "Activated",
                userId,
                $"Lease activated with journal entry {journalEntryId}.",
                ct);
            return lease;
        }, cancellationToken);
    }
}