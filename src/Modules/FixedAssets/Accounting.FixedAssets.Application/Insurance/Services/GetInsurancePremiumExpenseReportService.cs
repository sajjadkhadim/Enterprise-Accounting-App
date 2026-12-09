
using Accounting.FixedAssets.Application.Insurance.DTOs;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class GetInsurancePremiumExpenseReportService
{
    private readonly IFixedAssetInsurancePremiumPaymentRepository _paymentRepository;
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IJournalEntryRepository _journalRepository;

    public GetInsurancePremiumExpenseReportService(
        IFixedAssetInsurancePremiumPaymentRepository paymentRepository,
        IFixedAssetInsurancePolicyRepository policyRepository,
        IJournalEntryRepository journalRepository)
    {
        _paymentRepository = paymentRepository;
        _policyRepository = policyRepository;
        _journalRepository = journalRepository;
    }

    public async Task<IReadOnlyList<InsurancePremiumExpenseReportDto>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
            throw new ArgumentException("Tenant, company and accounting book IDs are required.");

        if (fromDate > toDate)
            throw new ArgumentException("From date cannot be after to date.");

        var payments = await _paymentRepository
            .GetByAccountingBookAndDateRangeAsync(
                tenantId,
                companyId,
                accountingBookId,
                fromDate,
                toDate,
                cancellationToken);

        var report = new List<InsurancePremiumExpenseReportDto>();

        foreach (var payment in payments)
        {
            var policy = await _policyRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                payment.InsurancePolicyId,
                cancellationToken);

            if (policy is null)
                continue;

            string? journalNumber = null;

            if (payment.JournalEntryId.HasValue)
            {
                var journal = await _journalRepository.GetByIdAsync(
                    payment.JournalEntryId.Value,
                    tenantId,
                    cancellationToken);

                journalNumber = journal?.JournalNumber;
            }

            report.Add(new InsurancePremiumExpenseReportDto(
                payment.Id,
                payment.InsurancePolicyId,
                policy.PolicyNumber,
                policy.InsurerName,
                payment.PaymentDate,
                payment.Amount,
                payment.CurrencyCode,
                payment.PaymentReference,
                payment.JournalEntryId,
                journalNumber));
        }

        return report;
    }
}
