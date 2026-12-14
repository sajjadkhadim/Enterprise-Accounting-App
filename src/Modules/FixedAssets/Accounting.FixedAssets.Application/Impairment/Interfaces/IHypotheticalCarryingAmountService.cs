
using Accounting.FixedAssets.Application.Impairment.DTOs;

namespace Accounting.FixedAssets.Application.Impairment.Interfaces;

public interface IHypotheticalCarryingAmountService
{
    Task<HypotheticalCarryingAmountResult> CalculateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fixedAssetId,
        DateOnly assessmentDate,
        CancellationToken cancellationToken = default);
}
