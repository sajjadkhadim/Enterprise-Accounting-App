using Accounting.FixedAssets.Application.Leases.DTOs;
using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class GetLeasePaymentSchedulesService
{
    private readonly ILeasePaymentScheduleRepository _scheduleRepository;

    public GetLeasePaymentSchedulesService(
        ILeasePaymentScheduleRepository scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<IReadOnlyList<LeasePaymentScheduleResponse>> GetByLeaseAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        CancellationToken cancellationToken = default)
    {
        var schedules = await _scheduleRepository.GetByLeaseAsync(
            tenantId,
            companyId,
            accountingBookId,
            leaseId,
            cancellationToken);

        return schedules
            .Select(schedule => new LeasePaymentScheduleResponse(
                schedule.Id,
                schedule.LeaseId,
                schedule.PeriodNumber,
                schedule.DueDate,
                schedule.OpeningLiability,
                schedule.PaymentAmount,
                schedule.InterestExpense,
                schedule.PrincipalPayment,
                schedule.ClosingLiability,
                schedule.AmountPaid,
                schedule.CurrencyCode,
                schedule.Status,
                schedule.PaidAtUtc))
            .ToList();
    }
}