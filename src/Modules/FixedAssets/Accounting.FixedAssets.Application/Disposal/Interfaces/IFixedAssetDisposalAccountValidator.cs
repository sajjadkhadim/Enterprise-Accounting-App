
namespace Accounting.FixedAssets.Application.Disposal.Interfaces;

public interface IFixedAssetDisposalAccountValidator
{
    Task ValidateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid disposalProceedsAccountId,
        Guid gainOnDisposalAccountId,
        Guid lossOnDisposalAccountId,
        CancellationToken cancellationToken = default);
}
