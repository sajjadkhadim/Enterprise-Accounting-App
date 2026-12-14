using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class PostLeasePaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILeasePaymentTransactionRepository _paymentRepository;
    private readonly ILeasePaymentScheduleRepository _scheduleRepository;
    private readonly PostJournalEntryService _postJournalService;

    public PostLeasePaymentService(
        IUnitOfWork unitOfWork,
        ILeasePaymentTransactionRepository paymentRepository,
        ILeasePaymentScheduleRepository scheduleRepository,
        PostJournalEntryService postJournalService)
    {
        _unitOfWork = unitOfWork;
        _paymentRepository = paymentRepository;
        _scheduleRepository = scheduleRepository;
        _postJournalService = postJournalService;
    }

    public async Task PostAsync(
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

            var schedule = await _scheduleRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                payment.PaymentScheduleId,
                ct);

            if (schedule is null || schedule.LeaseId != payment.LeaseId)
                throw new InvalidOperationException(
                    "The related lease payment schedule was not found.");

            await _postJournalService.ExecuteWithinTransactionAsync(
                payment.JournalEntryId.Value,
                tenantId,
                userId,
                ct);

            payment.MarkPosted();

            schedule.RecordPayment(
                payment.Amount,
                payment.JournalEntryId.Value);

            await _paymentRepository.SaveChangesAsync(ct);
            await _scheduleRepository.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);
    }
}