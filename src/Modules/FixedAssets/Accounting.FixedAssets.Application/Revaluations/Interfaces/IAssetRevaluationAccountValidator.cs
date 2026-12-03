namespace Accounting.FixedAssets.Application.Revaluations.Interfaces;

public interface IAssetRevaluationAccountValidator
{
    Task ValidateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default);
}