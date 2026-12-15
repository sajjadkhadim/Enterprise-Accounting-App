
using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Domain.Capitalization.Interfaces;

public interface IFixedAssetCipPeriodCloseRepository
{
    Task<FixedAssetCipPeriodClose?> GetByPeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default);

    Task<FixedAssetCipPeriodClose?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid periodCloseId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FixedAssetCipPeriodClose>> GetAllAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        FixedAssetCipPeriodClose periodClose,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
