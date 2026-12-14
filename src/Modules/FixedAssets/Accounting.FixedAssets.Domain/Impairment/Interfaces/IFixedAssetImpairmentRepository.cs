
using Accounting.FixedAssets.Domain.Impairment.Entities;

namespace Accounting.FixedAssets.Domain.Impairment.Interfaces;

public interface IFixedAssetImpairmentRepository
{
    Task<FixedAssetImpairment?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetImpairment>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetImpairment>> GetPostedByAssetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveImpairmentAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetImpairment impairment,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
