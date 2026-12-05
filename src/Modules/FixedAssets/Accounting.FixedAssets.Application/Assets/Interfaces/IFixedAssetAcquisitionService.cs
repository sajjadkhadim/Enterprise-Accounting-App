
using Accounting.FixedAssets.Application.Assets.DTOs;

namespace Accounting.FixedAssets.Application.Assets.Interfaces;

public interface IFixedAssetAcquisitionService
{
    Task<Guid> CreateAcquisitionJournalAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        CreateFixedAssetAcquisitionJournalRequest request,
        CancellationToken cancellationToken = default);
}
