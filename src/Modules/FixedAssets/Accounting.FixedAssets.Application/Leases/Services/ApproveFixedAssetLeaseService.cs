using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class ApproveFixedAssetLeaseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFixedAssetLeaseRepository _leaseRepository;
    private readonly RecordLeaseHistoryService _historyService;

    public ApproveFixedAssetLeaseService(
        IUnitOfWork unitOfWork,
        IFixedAssetLeaseRepository leaseRepository,
        RecordLeaseHistoryService historyService)
    {
        _unitOfWork = unitOfWork;
        _leaseRepository = leaseRepository;
        _historyService = historyService;
    }

    public async Task ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty ||
            accountingBookId == Guid.Empty || leaseId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("Valid tenant, company, accounting book, lease, and user IDs are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var lease = await _leaseRepository.GetByIdAsync(
                tenantId, companyId, accountingBookId, leaseId, ct);

            if (lease is null)
                throw new KeyNotFoundException("Lease was not found.");

            lease.Approve(userId);

            await _leaseRepository.SaveChangesAsync(ct);

            await _historyService.RecordAsync(
                tenantId,
                companyId,
                accountingBookId,
                leaseId,
                LeaseStatus.Approved,
                "Approved",
                userId,
                "Lease approved.",
                ct);

            return lease;
        }, cancellationToken);
    }
}