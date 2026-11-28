
using Accounting.AccountsPayable.Domain.Payments.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.AccountsPayable.Application.Payments.Services;

public sealed class VoidSupplierPaymentService
{
    private readonly ISupplierPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public VoidSupplierPaymentService(
        ISupplierPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (paymentId == Guid.Empty)
            throw new ArgumentException("Payment ID is required.");

        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var payment = await _paymentRepository.GetForUpdateAsync(
                    paymentId,
                    tenantId,
                    companyId,
                    ct);

                if (payment is null)
                    throw new InvalidOperationException(
                        "Supplier payment was not found.");

                payment.Void();

                await _paymentRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}
