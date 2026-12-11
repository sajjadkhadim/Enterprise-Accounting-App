using Accounting.FixedAssets.Domain.Disposal.Entities;

namespace Accounting.FixedAssets.Domain.Disposal.Interfaces;

public interface IFixedAssetDisposalRepository
{
    Task<FixedAssetDisposal?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId, Guid disposalId,
        CancellationToken cancellationToken = default);

    Task<bool> HasPostedDisposalsAfterDateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetDisposal>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<decimal> GetTotalPostedDisposalPercentageAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task<bool> HasOutstandingDisposalAsync(
       Guid tenantId,
       Guid companyId,
       Guid accountingBookId,
       Guid fixedAssetId,
       CancellationToken cancellationToken = default);
       
    Task AddAsync(
        FixedAssetDisposal disposal,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}