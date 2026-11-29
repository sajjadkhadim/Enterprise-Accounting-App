
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.AccountsReceivable.Application.Receipts.Services;

public sealed class VoidCustomerReceiptService
{
    private readonly ICustomerReceiptRepository _receiptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public VoidCustomerReceiptService(
        ICustomerReceiptRepository receiptRepository,
        IUnitOfWork unitOfWork)
    {
        _receiptRepository = receiptRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (receiptId == Guid.Empty ||
            tenantId == Guid.Empty ||
            companyId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Receipt, tenant and company IDs are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var receipt = await _receiptRepository.GetForUpdateAsync(
                    receiptId,
                    tenantId,
                    companyId,
                    ct);

                if (receipt is null)
                    throw new InvalidOperationException(
                        "Customer receipt was not found.");

                if (receipt.Status != CustomerReceiptStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft customer receipts can be voided.");

                receipt.Void();

                await _receiptRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}
