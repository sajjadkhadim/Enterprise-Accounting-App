using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class ApproveLeasePaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILeasePaymentTransactionRepository _paymentRepository;
    private readonly ApproveJournalEntryService _approveJournalService;

    public ApproveLeasePaymentService(
        IUnitOfWork unitOfWork,
        ILeasePaymentTransactionRepository paymentRepository,
        ApproveJournalEntryService approveJournalService)
    {
        _unitOfWork = unitOfWork;
        _paymentRepository = paymentRepository;
        _approveJournalService = approveJournalService;
    }

    public async Task ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid paymentTransactionId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            paymentTransactionId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var payment = await _paymentRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                paymentTransactionId,
                ct);

            if (payment is null)
                throw new KeyNotFoundException("Lease payment was not found.");

            if (payment.JournalEntryId is null)
                throw new InvalidOperationException(
                    "The lease payment has no associated journal entry.");

            await _approveJournalService.ExecuteWithinTransactionAsync(
                payment.JournalEntryId.Value,
                tenantId,
                userId,
                ct);

            payment.Approve();

            await _paymentRepository.SaveChangesAsync(ct);

            return true;

        }, cancellationToken);
    }
}