
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class RejectFixedAssetDisposalService
{
    private readonly IFixedAssetDisposalRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RejectFixedAssetDisposalService(
        IFixedAssetDisposalRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid disposalId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            disposalId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and disposal are required.");
        }

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("A rejection reason is required.");

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var disposal = await _repository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                disposalId,
                ct);

            if (disposal is null)
                throw new InvalidOperationException(
                    "Fixed asset disposal record was not found.");

            disposal.Reject(reason);

            await _repository.SaveChangesAsync(ct);
            return disposal;
        }, cancellationToken);
    }
}
