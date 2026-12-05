using Accounting.FixedAssets.Application.Reconciliation.DTOs;
using Accounting.FixedAssets.Application.Reconciliation.Interfaces;

namespace Accounting.FixedAssets.Application.Reconciliation.Services;

public sealed class GetFixedAssetGlReconciliationService
{
    private readonly IFixedAssetGlReconciliationRepository _repository;

    public GetFixedAssetGlReconciliationService(
        IFixedAssetGlReconciliationRepository repository)
    {
        _repository = repository;
    }

    public Task<FixedAssetGlReconciliationResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetGlReconciliationQuery query,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        ArgumentNullException.ThrowIfNull(query);

        if (query.AsOfDate == default)
            throw new ArgumentException("Reconciliation date is required.");

        if (query.CategoryId == Guid.Empty)
            throw new ArgumentException("Category ID cannot be empty.");

        return _repository.GetReconciliationAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);
    }
}