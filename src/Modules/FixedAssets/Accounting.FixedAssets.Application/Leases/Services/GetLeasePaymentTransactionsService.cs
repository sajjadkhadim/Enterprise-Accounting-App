
using Accounting.FixedAssets.Application.Leases.DTOs;
using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class GetLeasePaymentTransactionsService
{
    private readonly ILeasePaymentTransactionRepository _repository;

    public GetLeasePaymentTransactionsService(
        ILeasePaymentTransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<LeasePaymentTransactionResponse>> GetByScheduleAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid scheduleId,
        CancellationToken cancellationToken = default)
    {
        var transactions = await _repository.GetByScheduleAsync(
            tenantId,
            companyId,
            accountingBookId,
            scheduleId,
            cancellationToken);

        return transactions
            .Select(LeasePaymentTransactionResponse.FromEntity)
            .ToList();
    }
}
